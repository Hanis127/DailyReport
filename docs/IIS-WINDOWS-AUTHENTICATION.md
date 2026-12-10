# IIS Windows Authentication

DailyReport uses the Windows account authenticated by IIS. No application password or user-supplied author name is accepted.

## Requirements

- The IIS server and employee workstations are joined to the company Active Directory domain.
- The IIS **Windows Authentication** role service is installed.
- The IIS site is reachable over the company network (the existing firewall scope should remain restricted to the required internal subnets).

## Enable authentication on the site

1. Open **Server Manager → Add Roles and Features** if the Windows Authentication role service is not installed.
2. Under **Web Server (IIS) → Web Server → Security**, install **Windows Authentication**.
3. Open **IIS Manager** and select the **DailyReport** site.
4. Open **Authentication**.
5. Set **Windows Authentication** to **Enabled**.
6. Set **Anonymous Authentication** to **Disabled**.
7. Open Windows Authentication → Providers and keep **Negotiate** above **NTLM** (the default order is normally correct).
8. Recycle the DailyReport application pool.

Do not enable Basic Authentication. Keep the existing internal-network firewall restrictions.

## Browser behavior

On domain-joined Windows computers, Edge and Chrome normally use the current Windows session automatically for intranet sites. If a browser prompts for credentials or does not pass them automatically, have IT check the browser's Local Intranet / Windows Integrated Authentication policy for the DailyReport host. Do not work around this by accepting a username from the page or by trusting a client-supplied HTTP header.

## What the application records

ASP.NET Core receives the authenticated identity from IIS as `HttpContext.User.Identity.Name`, usually in the form `DOMAIN\\samAccountName`. The API uses that value on the server for both cell-note and manual-entry audit records. A client cannot choose or override the author.

The API's fallback authorization policy requires an authenticated user. The two health endpoints remain anonymous for monitoring. Static frontend files are served before endpoint authorization and contain no user-specific or confidential data.

The implementation records the domain login, not the person's friendly display name. Resolving a full display name would require a separate Active Directory lookup and is not necessary for reliable attribution.

## Verification after deployment

1. Open DailyReport from a domain-joined workstation.
2. In browser developer tools, request an API endpoint such as `/api/reports/2026/12`; it should return data without a login form or repeated prompt.
3. Save a manual entry or cell note.
4. Inspect the corresponding `CreatedBy` / `UpdatedBy` values in the **DailyReport application database**. They should contain the real `DOMAIN\\username`, not `internal-user`.
5. Test from a second domain account and confirm that the recorded author changes.

Do not run schema changes or write queries against the production `ACTIN` database. All note and manual-entry data remains in the dedicated `DailyReport` database.
