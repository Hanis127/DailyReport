# IIS Windows Authentication and AD-group authorization

DailyReport uses the Windows account authenticated by IIS. No application password or user-supplied author name is accepted. Access to the complete application is restricted to one configured Active Directory security group.

## Requirements

- The IIS server and employee workstations are joined to the company Active Directory domain.
- The IIS **Windows Authentication** role service is installed.
- The IIS site is reachable over the company network (the existing firewall scope should remain restricted to the required internal subnets).
- Create an AD **security** group for DailyReport users and add the intended employees to it.

## Configure the allowed AD group

The repository intentionally uses a placeholder. Replace it with the real domain and group name on the server:

```text
DOMAIN\DailyReportUsers
```

Set the following environment variable for the IIS-hosted application:

```text
DailyReportAuthorization__AllowedAdGroup=DOMAIN\DailyReportUsers
```

For an IIS deployment, add the variable to the existing `<aspNetCore>` element in the deployed `web.config`, inside its `<environmentVariables>` collection. Do not replace the rest of the generated `web.config`:

```xml
<environmentVariables>
  <environmentVariable
    name="DailyReportAuthorization__AllowedAdGroup"
    value="DOMAIN\DailyReportUsers" />
</environmentVariables>
```

If an `<environmentVariables>` collection already exists, add the variable to it rather than creating a second collection. Recycle the **DailyReport** application pool after changing the value.

The application fails at startup if this setting is missing. This is intentional: an unset group must never silently result in access for every authenticated domain user.

## IIS authentication

1. Open **Server Manager → Add Roles and Features** if the Windows Authentication role service is not installed.
2. Under **Web Server (IIS) → Web Server → Security**, install **Windows Authentication**.
3. Open **IIS Manager** and select the **DailyReport** site.
4. Open **Authentication**.
5. Set **Windows Authentication** to **Enabled**.
6. Set **Anonymous Authentication** to **Disabled**.
7. Open Windows Authentication → Providers and keep **Negotiate** above **NTLM** (the default order is normally correct).
8. Recycle the DailyReport application pool.

Do not enable Basic Authentication. Keep the existing internal-network firewall restrictions.

## What is protected

The configured group is checked twice:

- ASP.NET Core's fallback authorization policy requires both an authenticated Windows identity and membership in the configured AD group for every API endpoint.
- An authorization middleware check runs before default-document and static-file middleware. This is necessary because static HTML, JavaScript and CSS files do not pass through endpoint authorization.

Therefore users outside the group cannot load the web UI or call report, workplace, note, manual-entry, or Excel-export endpoints. Requests from authenticated users outside the group receive HTTP 403. Unauthenticated requests receive HTTP 401 and are challenged by IIS Windows Authentication.

The health endpoints are also behind the group check, even though their endpoint metadata permits anonymous access. The outer middleware is the gate for every request.

## Browser behavior

On domain-joined Windows computers, Edge and Chrome normally use the current Windows session automatically for intranet sites. If a browser prompts for credentials or does not pass them automatically, have IT check the browser's Local Intranet / Windows Integrated Authentication policy for the DailyReport host. Do not work around this by accepting a username from the page or by trusting a client-supplied HTTP header.

## What the application records

ASP.NET Core receives the authenticated identity from IIS as `HttpContext.User.Identity.Name`, usually in the form `DOMAIN\\samAccountName`. The API uses that value on the server for both cell-note and manual-entry audit records. A client cannot choose or override the author.

The implementation records the domain login, not the person's friendly display name. Resolving a full display name would require a separate Active Directory lookup and is not necessary for reliable attribution.

## Verification after deployment

1. Confirm the configured environment variable contains the actual `DOMAIN\\GroupName` value, not the placeholder.
2. Open DailyReport from a domain-joined workstation whose user belongs to the allowed group. The UI and API should work without a repeated login prompt.
3. Test with a domain account that is **not** a member of the group. It must receive HTTP 403 for both the site root and an API endpoint such as `/api/reports/2026/12`.
4. Add a test user to the group (or remove a test user) and verify access after the domain membership change has propagated. Sign out/in or refresh the Windows logon token if necessary.
5. Save a manual entry or cell note. Inspect the corresponding `CreatedBy` / `UpdatedBy` values in the **DailyReport application database**. They should contain the real `DOMAIN\\username`, not `internal-user`.

Do not run schema changes or write queries against the production `ACTIN` database. All note and manual-entry data remains in the dedicated `DailyReport` database.
