# Where our secrets live

Every secret is in Azure Key Vault. The app and the pipelines ask for it at the
moment they need it. Nobody copies it into a file.

**Change the supplier key without stopping the app**

1. Ask the supplier for a second key. Both keys work for one day.
2. Save the new one as a new version of the secret:
   `az keyvault secret set --vault-name VAULT --name Supplier--ApiKey --value ...`
3. Wait a minute, until `/settings` shows another fingerprint on every site.
4. Ask the supplier to switch the old key off.
