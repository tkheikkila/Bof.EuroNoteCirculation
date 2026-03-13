HTTP/1.1 200 OK

api-supported-versions: 3.0,4.0
cache-control: no-store, must-revalidate, no-cache
content-encoding: gzip
content-type: application/json; charset=utf-8
date: Thu, 12 Mar 2026 14:51:40 GMT
expires: Thu, 12 Mar 2026 14:51:41 GMT
license: Creative Common CC BY 4.0.
pragma: no-cache
request-context: appId=cid-v1:0a10c7ac-cf90-48dc-85b0-273b2a683bc4
strict-transport-security: max-age=2592000
transfer-encoding: chunked
vary: Accept-Encoding
x-powered-by: ASP.NET

```json
{
    "dataset": "BOF_BKN1_PUBL",
    "dimensions": [{
        "name": "FREQ",
        "description": "Frequency",
        "codelist": "CL_FREQ",
        "position": 1,
        "codelistValues": [{
            "value": "M",
            "description": "Monthly",
            "sortOrder": 7
        }]
    }, {
        "name": "REF_AREA",
        "description": "Reference area",
        "codelist": "CL_AREA",
        "position": 2,
        "codelistValues": [{
            "value": "FI",
            "description": "Finland",
            "sortOrder": 290
        }]
    }, {
        "name": "FUNCTIONAL_CAT",
        "description": "Functional category",
        "codelist": "CL_BOF_BKN1_TypeOf_FunctN",
        "position": 3,
        "codelistValues": [{
            "value": "NC",
            "description": "Net circulation",
            "sortOrder": 20
        }]
    }, {
        "name": "BOF_BKN1_TYPE",
        "description": "Money type",
        "codelist": "CL_BOF_BKN1_moneytype",
        "position": 4,
        "codelistValues": [{
            "value": "BN",
            "description": "Banknote number",
            "sortOrder": 1
        }]
    }, {
        "name": "CURRENCY",
        "description": "Currency",
        "codelist": "CL_CURRENCY",
        "position": 5,
        "codelistValues": [{
            "value": "EUR",
            "description": "Euro",
            "sortOrder": 73
        }]
    }, {
        "name": "BKN_DENOM",
        "description": "BKN denomination breakdown",
        "codelist": "CL_BOF_BKN1_Denomination",
        "position": 6,
        "codelistValues": [{
            "value": "B500",
            "description": "500 euro banknote",
            "sortOrder": 1
        }, {
            "value": "B200",
            "description": "200 euro banknote",
            "sortOrder": 2
        }, {
            "value": "B100",
            "description": "100 euro banknote",
            "sortOrder": 3
        }, {
            "value": "B10",
            "description": "10 euro banknote",
            "sortOrder": 22
        }, {
            "value": "B20",
            "description": "20 euro banknote",
            "sortOrder": 23
        }, {
            "value": "B5",
            "description": "5 euro banknote",
            "sortOrder": 24
        }, {
            "value": "B50",
            "description": "B50",
            "sortOrder": 25
        }]
    }, {
        "name": "SERIES_LABEL",
        "description": "Banknote / Coin series",
        "codelist": "CL_BOF_BKN1_Series_labelN",
        "position": 7,
        "codelistValues": [{
            "value": "ALL",
            "description": "All euro series",
            "sortOrder": 1
        }]
    }, {
        "name": "UNIT",
        "description": "Unit",
        "codelist": "CL_BOF_BKN1_Units",
        "position": 8,
        "codelistValues": [{
            "value": "PN",
            "description": "Pieces",
            "sortOrder": 1
        }, {
            "value": "PV",
            "description": "Value in basic units",
            "sortOrder": 5
        }]
    }, {
        "name": "ADJUSTMENT_DETAIL",
        "description": "Adjustment detail",
        "codelist": "CL_BOF_BKN1_Integration_t",
        "position": 9,
        "codelistValues": [{
            "value": "ST",
            "description": "Stock",
            "sortOrder": 2
        }]
    }, {
        "name": "OWNER",
        "description": "Owner",
        "codelist": "CL_BOF_BKN1_Owner",
        "position": 10,
        "codelistValues": [{
            "value": "F",
            "description": "BoF",
            "sortOrder": 1
        }]
    }, {
        "name": "QUALITY",
        "description": "QUALITY",
        "codelist": "CL_BOF_BKN1_Quality",
        "position": 11,
        "codelistValues": [{
            "value": "XX",
            "description": "Not specified",
            "sortOrder": 0
        }]
    }, {
        "name": "SOURCE_AGENCY",
        "description": "Source agency",
        "codelist": "CL_ORGANISATION",
        "position": 17,
        "codelistValues": [{
            "value": "FI2",
            "description": "Bank of Finland (Finland)",
            "sortOrder": 47
        }]
    }],
    "metadatas": []
}
```