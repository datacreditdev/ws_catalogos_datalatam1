using System;
using System.Collections;
using System.Configuration;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;

/// <summary>
/// Descripción breve de ServicePLD
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class ServicePLD : System.Web.Services.WebService {

    Engine oE = new Engine();
    Parameters oP = new Parameters();
    Funciones func = new Funciones();
    public string cdgEmpresa;

    public ServicePLD () {
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa"); 
    }

    //OBTIENE LA INFORMACION DEL CATALOGO SELECCIONADO
    [WebMethod]
    public string getCatalogoGralPLD(int tipo, string[] Params)
    {
        CatalogosGeneralesPLD cg = new CatalogosGeneralesPLD();
        string res = string.Empty;
        string codigo = string.Empty;
        
        switch (tipo)
        {
            case 1:
                res = cg.getFactorRiesgo();
                break;
            case 2:
                codigo = Params[0];
                res = cg.getTipoCritRiesgo(codigo);
                break;
            case 3:
                codigo = Params[0];
                res = cg.getCriterioRiesgo(codigo);
                break;
            case 4:
                res = cg.getAlertaPLD();
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION SOLICITADA DEL ACREDITADO INDICADO
    [WebMethod]
    public string getInfoAcredPLD(int tipo, string[] Params)
    {
        InfoAcreditadoPLD info = new InfoAcreditadoPLD();
        string res = string.Empty;
        string acred = string.Empty;
        string nomAcred = string.Empty;
        string aPaterno = string.Empty;
        string usuario = string.Empty;

        switch (tipo)
        {
            case 1:
                usuario = Params[0];
                acred = Params[1];
                nomAcred = Params[2];
                aPaterno = Params[3];
                res = info.getListaAcred(usuario, acred, nomAcred, aPaterno);
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION SOLICITADA
    [WebMethod]
    public string getInfoRegistroPLD(int tipo, string[] Params)
    {
        InfoRegistroPLD info = new InfoRegistroPLD();
        string res = string.Empty;
        string codigo = string.Empty;
        string fecha = string.Empty;
        string sec = string.Empty;

        switch (tipo)
        {
            case 1:
                codigo = Params[0];
                res = info.getInfoCriterioRiesgo(codigo);
                break;
            case 2:
                fecha = Params[0];
                sec = Params[1];
                res = info.getInfoAlertaPLD(fecha, sec);
                break;
            case 3:
                res = info.getInfoParametrosPLD();
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION DEL CATALOGO SELECCIONADO
    [WebMethod]
    public string getListadoPLD(int tipo, string[] Params)
    {
        InfoListadoPLD il = new InfoListadoPLD();
        string res = string.Empty;
        string fecha = string.Empty;
        string fecFin = string.Empty;
        string estatus = string.Empty;
        
        switch (tipo)
        {
            case 1:
                estatus = Params[0];
                fecha = Params[1];
                fecFin = Params[2];
                res = il.getListaAlertas(estatus, fecha, fecFin);
                break;
        }
        return res;
    }
}

