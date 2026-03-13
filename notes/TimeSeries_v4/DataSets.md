HTTP/1.1 200 OK

api-supported-versions: 3.0,4.0
cache-control: no-store, must-revalidate, no-cache
content-encoding: gzip
content-type: application/json; charset=utf-8
date: Thu, 12 Mar 2026 14:48:44 GMT
expires: Thu, 12 Mar 2026 14:48:44 GMT
license: Creative Common CC BY 4.0.
pragma: no-cache
request-context: appId=cid-v1:0a10c7ac-cf90-48dc-85b0-273b2a683bc4
strict-transport-security: max-age=2592000
transfer-encoding: chunked
vary: Accept-Encoding
x-powered-by: ASP.NET

```json
{
    "datasets": [{
        "name": "BOF_BKN1_PUBL",
        "description": "The data set provides monthly information on the issuance of euro banknotes in Finland as at the last calendar day of a month. The issuance equals the total euro banknotes put into circulation by the Bank of Finland, minus all euro banknotes returned to the Bank of Finland. Outstanding amounts may also be negative if the value/number of banknotes returned is greater than the value/number issued because of banknote migration between the euro area countries.",
        "csvLink": "",
        "countOfSeries": 14
    }, {
        "name": "BOF_BSI1_PUBL",
        "description": "The data set provides monthly information on the Bank of Finland\u0027s balance sheet as of the last Friday of the month. The data includes time series of balance sheet items.",
        "csvLink": "",
        "countOfSeries": 67
    }, {
        "name": "BOF_CSEC_PUBL",
        "description": "The dataset provides monthly information on debt securities issued by Finnish residents at sector level. The data set includes stocks at market and face value, gross issues, redemptions, net issues, revaluations and reclassifications. Figures are in millions of euros. Data comes from ESCB securities database and is complemented with data on non-ISIN securities collected by the Bank of Finland.\r\n",
        "csvLink": "",
        "countOfSeries": 432
    }, {
        "name": "BOF_CSEC_SHR_PUBL",
        "description": "The dataset provides monthly information on quoted shares issued by Finnish residents at sector level. The data set includes stocks at market value, gross issues, net issues, redemptions, revaluations and reclassifications. Figures are in millions of euros. Data is compiled in ESCB securities database.",
        "csvLink": "",
        "countOfSeries": 44
    }, {
        "name": "IVF_PUBL",
        "description": "The dataset provides information on liabilities and assets collected from UCITS and non-UCITS funds registered in Finland. The data on fund share liabilities of is at fund type level. From the funds\u0027 assets, the data covers investments in fund shares, shares of equity, and bonds. The data is broken down into information on open-end and closed-end funds.",
        "csvLink": "https://bofprvrpopendatast.blob.core.windows.net/csv/ivf_publ.csv",
        "countOfSeries": 214
    }, {
        "name": "MFI_PUBL",
        "description": "The dataset provides information on loans and deposits, collected from credit institutions. The data covers loans and deposits in all currencies, converted into euro. Data are available on stocks, new drawdowns, new agreements and annualised agreed rates. Loans to households are broken down by the purpose of loan. For consumer credit, there is also information on the type of collateral. New drawdowns of loans to non-financial corporations are broken down by the size of loan. Deposits are broken down in deposits with agreed maturity, investment deposits and overnight deposits.",
        "csvLink": "https://bofprvrpopendatast.blob.core.windows.net/csv/mfi_publ.csv",
        "countOfSeries": 1344
    }, {
        "name": "OFI_PUBL",
        "description": "The data set provides information on loans, collected from other financial institutions. The data covers loans in all currencies, converted into euro. Data are available on loan stocks, new drawdowns, annualised agreed rates and annual percentage rates of charge. Loans to households are broken down by loan purpose into consumption credit and other loans. Consumption credit is further broken down into vehicle loans and other consumption credit than vehicle loans. Data on non-performing stocks and type of collateral is also available. Loans to non-financial corporations are broken down by type of loan, firm industry and size as well as type of loan interest rate linkage. Data is also available on non-performing stock. Loans to both households and non-financial corporations are additionally broken down by reporter group.",
        "csvLink": "",
        "countOfSeries": 201
    }, {
        "name": "PAY_PUBL",
        "description": "The dataset provides quarterly information on payment transactions collected from domestic credit and payment institutions as well as foreign credit and payment institutions\u2019 branches and subsidiaries located in Finland. The data covers card payments, both from the issuing and acquiring side, and sent credit transfers. The card payment data is broken down by the method of payment and aggregated country groups based on the counterparty\u2019s PSP location and terminal location. The credit transfer data is broken down by aggregated country groups based on the counterparty\u2019s PSP location. Number of transactions are in millions and value of transactions in millions of euros.",
        "csvLink": "",
        "countOfSeries": 255
    }]
}
```