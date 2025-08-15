using System;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Xml;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel.Syndication;

/// <summary>
/// Descripción breve de InfoAcreditado
/// </summary>
public class InfoAcreditadoPLD
{
    Engine oE = new Engine();
    private string cdgEmpresa;

	public InfoAcreditadoPLD()
	{
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
	}

    //OBTIENE LA INFORMACION GENERAL DE LOS ACREDITADOS QUE CUMPLAN CON LOS CRITERIOS
    public string getListaAcred(string usuario, string codigo, string aPaterno, string aMaterno)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string query = string.Empty;
        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";

        //INFORMACION DE ACREDITADOS DE CREDITOS INDIVIDUALES
        query = "SELECT CL.* , " +
                "CL.CODIGO AS CDGCL, " +
                "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') AS NOMBRE_CL, " +
                "CL.CDGCO AS COORD, " +
                "DECODE(CN.CDGNS,NULL,'Individual','Grupo') AS TIPOPREST, " +
                "NULL AS CDGNS, " +
                "NULL AS GRUPO, " +
                "CO.NOMBRE AS NOMCO, " +
                "CN.FIN, 'Activo' AS Estatus1, " +
                "(SELECT TO_CHAR(MAX(FIN),'DD/MM/YYYY') FROM MICROSEGURO WHERE CDGEM = CL.CDGEM AND CDGCL = CL.CODIGO) VIGSEG, " +
                "(SELECT TO_CHAR(MAX(ALTA),'DD/MM/YYYY') FROM CL_MARCA WHERE CDGEM = CL.CDGEM AND CDGCL = CL.CODIGO AND TIPOMARCA = 'LN' AND ESTATUS = 'A') LISTANEG, " +
                "(SELECT TO_CHAR(MAX(ALTA),'DD/MM/YYYY') FROM CL_MARCA WHERE CDGEM = CL.CDGEM AND CDGCL = CL.CODIGO AND TIPOMARCA = 'EN' AND ESTATUS = 'A') LCSDI " +
                "FROM CL, CN, CO, PE " +
                "WHERE  CL.CDGEM = '" + empresa + "' " +
                "AND CO.CDGEM(+) = '" + empresa + "' " +
                "AND CL.CDGCO IN (SELECT CDGCO COORD FROM PCO WHERE CDGEM = '" + empresa + "' AND CDGPE = '" + usuario + "') " +
                "AND CO.CDGEM = PE.CDGEM " +
                "AND PE.CODIGO =  '" + usuario + "' " +
                "AND ((PE.PUESTO = 'A' AND CL.CDGPRPE =  '" + usuario + "' ) OR (PE.PUESTO = 'A'  AND CL.CDGOCPE =  '" + usuario + "' ) OR (PE.PUESTO <> 'A')) " +
                "AND CL.CDGEM  = CN.CDGEM(+) " +
                "AND CL.CODIGO = CN.CDGCL(+) " +
                "AND CL.CODIGO LIKE UPPER( '" + codigo + "%' ) " +
                "AND (UPPER(CL.PRIMAPE) LIKE UPPER( '" + aPaterno + "%' )) " +
                "AND CO.CDGEM(+) = CL.CDGEM " +
                "AND CO.CODIGO (+)= CL.CDGCO " +
                "AND NVL(UPPER(CL.SEGAPE),' ') LIKE UPPER( '" + aMaterno + "%' ) " +
                "AND CN.FIN(+) IS NULL " +
                "AND DECODE(CN.CDGNS,NULL,'Individual','Grupo') = 'Individual' " +
            //INFORMACION DE ACREDITADOS DE CREDITOS GRUPALES
                "UNION SELECT CL.*, " +
                "CL.CODIGO AS CDGCL, " +
                "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') AS NOMBRE_CL, " +
                "DECODE (CL.CDGCO, NULL, NS.CDGCO, CL.CDGCO) AS COORD, " +
                "DECODE(CN.CDGNS,NULL,'Individual','Grupo')  AS TIPOPREST, " +
                "CN.CDGNS, " +
                "NS.NOMBRE AS GRUPO, " +
                "(SELECT CO.NOMBRE FROM CO WHERE CDGEM = '" + empresa + "' AND CO.CODIGO = DECODE (CL.CDGCO, NULL, NS.CDGCO, CL.CDGCO)) AS NOMCO, " +
                "CN.FIN, " +
                "DECODE(CN.ESTATUS,'A','Activo','C','Cambio','B','Baja') AS Estatus1, " +
                "(SELECT TO_CHAR(MAX(FIN),'DD/MM/YYYY') FROM MICROSEGURO WHERE CDGEM = CL.CDGEM AND CDGCL = CL.CODIGO) VIGSEG, " +
                "(SELECT TO_CHAR(MAX(ALTA),'DD/MM/YYYY') FROM CL_MARCA WHERE CDGEM = CL.CDGEM AND CDGCL = CL.CODIGO AND TIPOMARCA = 'LN' AND ESTATUS = 'A') LISTANEG, " +
                "(SELECT TO_CHAR(MAX(ALTA),'DD/MM/YYYY') FROM CL_MARCA WHERE CDGEM = CL.CDGEM AND CDGCL = CL.CODIGO AND TIPOMARCA = 'EN' AND ESTATUS = 'A') LCSDI " +
                "FROM CL, CN, NS, CO, PE " +
                "WHERE  CL.CDGEM  =  '" + empresa + "' " +
                "AND NS.CDGEM =  '" + empresa + "' " +
                "AND CO.CDGEM(+)=  '" + empresa + "' " +
                "AND CL.CDGEM  = CN.CDGEM(+) " +
                "AND CL.CODIGO = CN.CDGCL(+) " +
                "AND CL.CODIGO LIKE UPPER( '" + codigo + "%' ) " +
                "AND (UPPER(CL.PRIMAPE) LIKE UPPER( '" + aPaterno + "%' )) " +
                "AND NS.CDGEM(+) = CN.CDGEM " +
                "AND NS.CODIGO(+) = CN.CDGNS " +
                "AND CO.CDGEM(+) = NS.CDGEM " +
                "AND CO.CODIGO(+) = NS.CDGCO " +
                "AND NVL(UPPER(CL.SEGAPE),' ') LIKE UPPER( '" + aMaterno + "%' ) " +
                "AND CN.FIN(+) IS NULL " +
                "AND DECODE(CN.CDGNS,NULL,'Individual','Grupo') = 'Grupo' " +
                "AND NS.CDGCO IN (SELECT CDGCO COORD FROM PCO WHERE CDGEM = '" + empresa + "' AND CDGPE = '" + usuario + "') " +
                "AND CO.CDGEM = PE.CDGEM " +
                "AND PE.CODIGO =  '" + usuario + "' " +
                "AND ((PE.PUESTO = 'A' AND CL.CDGPRPE =  '" + usuario + "' ) OR (PE.PUESTO = 'A'  AND CL.CDGOCPE =  '" + usuario + "' ) OR (PE.PUESTO <> 'A')) ";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }
}
