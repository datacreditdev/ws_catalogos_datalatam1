using System;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.IO;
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

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Service : System.Web.Services.WebService
{
    Parameters oP = new Parameters();
    Engine oE = new Engine();
    Funciones func = new Funciones();
    public string cdgEmpresa;

    public Service () {
        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
    }

    //OBTIENE LA INFORMACION SOLICITADA DEL ACREDITADO INDICADO
    [WebMethod]
    public string getInfoAcred(int tipo, string[] Params)
    {
        InfoAcreditado info = new InfoAcreditado();
        string res = string.Empty;
        string acred = string.Empty;
        string curp = string.Empty;
        string grupo = string.Empty;
        string ciclo = string.Empty;
        string autor = string.Empty;
        string sec = string.Empty;
        string fecha = string.Empty;
        string nomAcred = string.Empty;
        string aPaterno = string.Empty;
        string aMaterno = string.Empty;
        string usuario = string.Empty;
        switch (tipo) { 
            case 1:
                acred = Params[0];
                res = info.getInfoAcred(acred);
                break;
            case 2:
                res = info.getCURP(Params[0],Params[1],Params[2],Params[3],Params[4],Params[5]);
                break;
            case 3:
                grupo = Params[0];
                acred = Params[1];
                nomAcred = Params[2];
                res = info.getAcred(grupo, acred, nomAcred);
                break;
            case 4:
                acred = Params[0];
                res = info.getNvoProyecto(acred);
                break;
            case 5:
                acred = Params[0];
                res = info.getProyAcred(acred);
                break;
            case 6:
                acred = Params[0];
                res = info.getDirAcred(acred);
                break;
            case 7:
                usuario = Params[0];
                acred = Params[1];
                aPaterno = Params[2];
                aMaterno = Params[3];
                //Acreditados pertencientes a un grupo
                res = info.getListaAcred(usuario, acred, aPaterno, aMaterno);
                break;
            case 8:
                acred = Params[0];
                ciclo = Params[1];
                res = info.getInfoSolicAcred(acred, ciclo);
                break;
            case 9:
                usuario = Params[0];
                acred = Params[1];
                nomAcred = Params[2];
                aPaterno = Params[3];
                //Acreditados sin grupo asignado
                res = info.getListaAcredInd(usuario, acred, nomAcred, aPaterno);
                break;
            case 10:
                acred = Params[0];
                curp = Params[1];
                res = info.getAcredListaNegra(acred, curp);
                break;
            case 11:
                break;
            case 12:
                acred = Params[0];
                res = info.getCredRevolvente(acred);
                break;
            case 13:
                acred = Params[0];
                ciclo = Params[1];
                sec = Params[2];
                fecha = Params[3];
                res = info.getInfoSolicRevAcred(acred, ciclo, sec, fecha);
                break;
            case 14:
                acred = Params[0];
                res = info.getListaSolicDispAcred(acred);
                break;
            case 15:
                acred = Params[0];
                res = info.getListaCredRevolvente(acred);
                break;
            case 16:
                acred = Params[0];
                fecha = Params[1];
                res = info.getInfoCredRevolvente(acred, fecha);
                break;
            case 17:
                acred = Params[0];
                res = info.getListaGarantiaAcred(acred);
                break;
            case 18:
                acred = Params[0];
                ciclo = Params[1];
                res = info.getInfoPrnAcred(acred, ciclo);
                break;
            case 19:
                acred = Params[0];
                ciclo = Params[1];
                autor = Params[2];
                sec = Params[3];
                res = info.getInfoPrnDispAcred(acred, ciclo, autor, sec);
                break;
            case 20:
                acred = Params[0];
                aPaterno = Params[1];
                aMaterno = Params[2];
                fecha = Params[3];
                usuario = Params[4];
                res = info.getAcredDesChqDisp(acred, aPaterno, aMaterno, fecha, usuario);
                break;
            case 21:
                acred = Params[0];
                nomAcred = Params[1];
                aPaterno = Params[2];
                fecha = Params[3];
                usuario = Params[4];
                res = info.getAcredDispersion(acred, nomAcred, aPaterno, fecha, usuario);
                break;
            case 22:
                acred = Params[0];
                ciclo = Params[1];
                autor = Params[2];
                res = info.getSituacionPresAcred(acred, ciclo, autor);
                break;
            case 23:
                acred = Params[0];
                sec = Params[1];
                res = info.getListaPersonasRelac(acred, sec);
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION SOLICITADA DE GRUPO O ACREDITADO
    [WebMethod]
    public string getInfoGeneral(int tipo, string[] Params)
    {
        InfoGeneral info = new InfoGeneral();
        int tipoParam;
        string res = string.Empty;
        string sucursal = string.Empty;
        string cuenta = string.Empty;
        string fecha = string.Empty;
        string usuario = string.Empty;
        string tipoProd = string.Empty;
        string prodCred = string.Empty;
        string codigo = string.Empty;
        string tipoCred = string.Empty;
        string ciclo = string.Empty;
        switch (tipo)
        {
            case 1:
                codigo = Params[0];
                tipoCred = Params[1];
                res = info.getNvoCicloSolic(codigo, tipoCred);
                break;
            case 2:
                codigo = Params[0];
                res = info.getSituacionSolic(codigo);
                break;
            case 3:
                codigo = Params[0];
                tipoCred = Params[1];
                ciclo = Params[2];
                res = info.getHorarioReunion(codigo, tipoCred, ciclo);
                break;
            case 4:
                codigo = Params[0];
                ciclo = Params[1];
                tipoCred = Params[2];
                res = info.getInfoPrnAcred(codigo, ciclo, tipoCred);
                break;
            case 5:
                codigo = Params[0];
                ciclo = Params[1];
                tipoCred = Params[2];
                res = info.getInfoCredExc(codigo, ciclo, tipoCred);
                break;
            case 6:
                codigo = Params[0];
                ciclo = Params[1];
                tipoCred = Params[2];
                usuario = Params[3];
                res = info.getDevExcedente(codigo, ciclo, tipoCred, usuario);
                break;
            case 7:
                tipoProd = Params[0];
                codigo = Params[1];
                tipoCred = Params[2];
                usuario = Params[3];
                res = info.getReimpCheques(tipoProd, codigo, tipoCred, usuario);
                break;
            case 8:
                tipoParam = Convert.ToInt16(Params[0]);
                sucursal = Params[1];
                cuenta = Params[2];
                fecha = Params[3];
                codigo = Params[4];
                ciclo = Params[5];
                tipoCred = Params[6];
                res = info.getAcredCheque(tipoParam, sucursal, cuenta, fecha, codigo, ciclo, tipoCred);
                break;
            case 9:
                codigo = Params[0];
                tipoCred = Params[1];
                ciclo = Params[2];
                res = info.getSaldoComSeg(codigo, tipoCred, ciclo);
                break;
            case 10:
                codigo = Params[0];
                tipoCred = Params[1];
                ciclo = Params[2];
                res = info.getSaldoCapInt(codigo, tipoCred, ciclo);
                break;
            case 11:
                codigo = Params[0];
                ciclo = Params[1];
                tipoCred = Params[2];
                res = info.getResEvaluacion(codigo, ciclo, tipoCred);
                break;
            case 12:
                tipoProd = Params[0];
                prodCred = Params[1];
                res = info.getActivaContSolic(tipoProd, prodCred);
                break;
            case 13:
                codigo = Params[0];
                ciclo = Params[1];
                tipoCred = Params[2];
                fecha = Params[3];
                res = info.getSimulacion(codigo, ciclo, tipoCred, fecha);
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION SOLICITADA DE GRUPO
    [WebMethod]
    public string getInfoGrupo(int tipo, string[] Params)
    {
        InfoGrupo info = new InfoGrupo();
        int tipoParam;
        string res = string.Empty;
        string usuario = string.Empty;
        string sucursal = string.Empty;
        string cuenta = string.Empty;
        string fecha = string.Empty;
        string grupo = string.Empty;
        string ciclo = string.Empty;
        string nomGrupo = string.Empty;
        string tipoProd = string.Empty;
        string tipoDoc = string.Empty;
        switch (tipo)
        {
            case 2:
                tipoParam = Convert.ToInt16(Params[0]);
                grupo = Params[1];
                res = info.getInfoGrupo(tipoParam, grupo);
                break;
            case 3:
                grupo = Params[0];
                res = info.getNumeroIntGrupo(grupo);
                break;
            case 4:
                grupo = Params[0];
                ciclo = Params[1];
                res = info.getInfoSolic(grupo, ciclo);
                break;
            case 5:
                grupo = Params[0];
                ciclo = Params[1];
                res = info.getSituacionPres(grupo, ciclo);
                break;
            case 6:
                grupo = Params[0];
                res = info.getInfoPrnRelac(grupo);
                break;
            case 7:
                grupo = Params[0];
                usuario = Params[1];
                res = info.getGLGrupo(grupo, usuario);
                break;
            case 8:
                grupo = Params[0];
                ciclo = Params[1];
                res = info.getMesaDirectiva(grupo, ciclo);
                break;
            case 9:
                tipoDoc = Params[0];
                grupo = Params[1];
                usuario = Params[2];
                res = info.getReimpCheques(tipoDoc, grupo, usuario);
                break;
            case 10:
                grupo = Params[0];
                ciclo = Params[1];
                res = info.getInfoAnalisisEv(grupo, ciclo);
                break;
            case 12:
                grupo = Params[0];
                ciclo = Params[1];
                res = info.getEdoCuenta(grupo, ciclo);
                break;
            case 13:
                grupo = Params[0];
                ciclo = Params[1];
                res = info.getTotalPagar(grupo, ciclo);
                break;
            case 14:
                grupo = Params[0];
                ciclo = Params[1];
                res = info.getInfoCredito(grupo, ciclo);
                break;
            case 15:
                grupo = Params[0];
                ciclo = Params[1];
                res = info.getSaldoGrupo(grupo, ciclo);
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION SOLICITADA
    [WebMethod]
    public string getInfoRegistro(int tipo, string[] Params)
    {
        InfoRegistro info = new InfoRegistro();
        string res = string.Empty;
        int tipoParam;
        int tipoCta;
        string fecha = string.Empty;
        string fecIni = string.Empty;
        string fecFin = string.Empty;
        string cuenta = string.Empty;
        string nomCta = string.Empty;
        string chequera = string.Empty;
        string sucursal = string.Empty;
        string region = string.Empty;
        string tipoProd = string.Empty;
        string prodCred = string.Empty;
        string codigo = string.Empty;
        string cdgclns = string.Empty;
        string ciclo = string.Empty;
        string sec = string.Empty;
        string usuario = string.Empty;
        string instBanc = string.Empty;
        string sucBanc = string.Empty;
        string entFed = string.Empty;
        string munic = string.Empty;
        string loc = string.Empty;
        string col = string.Empty;
        string sexo = string.Empty;
        string orgFond = string.Empty;
        string lineaCred = string.Empty;
        string disp = string.Empty;
        string sector = string.Empty;
        string giro = string.Empty;
        string fideicomiso = string.Empty;
        string suplemento = string.Empty;
        string clave = string.Empty;
        string alias = string.Empty;
        string moneda = string.Empty;
        string asesor = string.Empty;
        switch (tipo)
        {
            case 1:
                tipoProd = Params[0];
                prodCred = Params[1];
                res = info.getInfoProdCred(tipoProd, prodCred);
                break;
            case 2:
                tipoProd = Params[0];
                prodCred = Params[1];
                ciclo = Params[2];
                res = info.getInfoCiclo(tipoProd, prodCred, ciclo);
                break;
            case 3:
                tipoCta = Convert.ToInt32(Params[0]);
                cuenta = Params[1];
                nomCta = Params[2];
                usuario = Params[3];
                sucursal = Params[4];
                res = info.getInfoCuenta(tipoCta, cuenta, nomCta, usuario, sucursal);
                break;
            case 4:
                region = Params[0];
                res = info.getInfoReg(region);
                break;
            case 5:
                cuenta = Params[0];
                sucursal = Params[1];
                res = info.getInfoSigCheque(cuenta, sucursal);
                break;
            case 6:
                region = Params[0];
                sucursal = Params[1];
                res = info.getInfoCoord(region, sucursal);
                break;
            case 7:
                instBanc = Params[0];
                sucBanc = Params[1];
                res = info.getInfoSucBancaria(instBanc, sucBanc);
                break;
            case 8:
                instBanc = Params[0];
                sucBanc = Params[1];
                cuenta = Params[2];
                res = info.getInfoCuentaBancaria(instBanc, sucBanc, cuenta);
                break;
            case 9:
                entFed = Params[0];
                munic = Params[1];
                loc = Params[2];
                res = info.getInfoLoc(entFed, munic, loc);
                break;
            case 10:
                entFed = Params[0];
                munic = Params[1];
                loc = Params[2];
                col = Params[3];
                res = info.getInfoCol(entFed, munic, loc, col);
                break;
            case 11:
                orgFond = Params[0];
                res = info.getInfoOrgFond(orgFond);
                break;
            case 12:
                orgFond = Params[0];
                lineaCred = Params[1];
                res = info.getInfoLineaCred(orgFond, lineaCred);
                break;
            case 13:
                orgFond = Params[0];
                lineaCred = Params[1];
                disp = Params[2];
                fecha = Params[3];
                res = info.getInfoDisposicion(orgFond, lineaCred, disp, fecha); 
                break;
            case 14:
                cuenta = Params[0];
                res = info.getInfoCuentaChequera(cuenta);
                break;
            case 15:
                cuenta = Params[0];
                sucursal = Params[1];
                chequera = Params[2];
                res = info.getInfoChequera(cuenta, sucursal, chequera);
                break;
            case 16:
                res = info.getCodigoCtaBancaria();
                break;
            case 17:
                res = info.getCodigoOrgFond();
                break;
            case 18:
                orgFond = Params[0];
                res = info.getCodigoLineaCred(orgFond);
                break;
            case 19:
                orgFond = Params[0];
                lineaCred = Params[1];
                res = info.getCodigoDisposicion(orgFond, lineaCred);
                break;
            case 20:
                instBanc = Params[0];
                res = info.getCodigoSucBancaria(instBanc);
                break;
            case 21:
                orgFond = Params[0];
                lineaCred = Params[1];
                disp = Params[2];
                res = info.getTablaAmortDisp(orgFond, lineaCred, disp);
                break;
            case 22:
                tipoParam = Convert.ToInt16(Params[0]);
                cdgclns = Params[1];
                ciclo = Params[2];
                fecha = Params[3];
                sec = Params[4];
                usuario = Params[5];
                res = info.getInfoControlPagos(tipoParam, cdgclns, ciclo, fecha, sec, usuario);
                break;
            case 23:
                tipoParam = Convert.ToInt16(Params[0]);
                cdgclns = Params[1];
                ciclo = Params[2];
                fecha = Params[3];
                sec = Params[4];
                usuario = Params[5];
                res = info.getInfoControlPagosAcred(tipoParam, cdgclns, ciclo, fecha, sec, usuario);
                break;
            case 24:
                orgFond = Params[0];
                lineaCred = Params[1];
                disp = Params[2];
                res = info.getInfoMunicDisp(orgFond, lineaCred, disp);
                break;
            case 25:
                codigo = Params[0];
                res = info.getInfoOrigenRec(codigo);
                break;
            case 26:
                codigo = Params[0];
                res = info.getInfoDestinoRec(codigo);
                break;
            case 27:
                codigo = Params[0];
                res = info.getInfoEntidad(codigo);
                break;
            case 28:
                codigo = Params[0];
                res = info.getInfoTipoPers(codigo);
                break;
            case 29:
                fecha = Params[0];
                sec = Params[1];
                res = info.getInfoAlertaPLD(fecha, sec);
                break;
            case 30:
                cdgclns = Params[0];
                fecha = Params[1];
                res = info.getInfoNivelRiesgoAcred(cdgclns, fecha);
                break;
            case 31:
                codigo = Params[0];
                res = info.getInfoPersona(codigo);
                break;
            case 32:
                tipoParam = Convert.ToInt16(Params[0]);
                res = info.getInfoBanco(tipoParam);
                break;
            case 33:
                codigo = Params[0];
                sec = Params[1];
                res = info.getInfoDocumento(codigo, sec);
                break;
            case 34:
                codigo = Params[0];
                res = info.getInfoSector(codigo);
                break;
            case 35:
                sector = Params[0];
                codigo = Params[1];
                res = info.getInfoGiro(sector, codigo);
                break;
            case 36:
                sector = Params[0];
                giro = Params[1];
                codigo = Params[2];
                res = info.getInfoActividad(sector, giro, codigo);
                break;
            case 37:
                codigo = Params[0];
                ciclo = Params[1];
                fecha = Params[2];
                res = info.getEncTablaAmort(codigo, ciclo, fecha);
                break;
            case 38:
                res = info.getInfoOpRelevantes();
                break;
            case 39:
                tipoProd = Params[0];
                sucursal = Params[1];
                res = info.getProdCred(tipoProd, sucursal);
                break;
            case 40:
                codigo = Params[0];
                res = info.getInfoRepo(codigo);
                break;
            case 41:
                res = info.getCodigoFideicomiso();
                break;
            case 42:
                codigo = Params[0];
                res = info.getInfoFideicomiso(codigo);
                break;
            case 43:
                fideicomiso = Params[0];
                res = info.getCodigoSuplemento(fideicomiso);
                break;
            case 44:
                fideicomiso = Params[0];
                codigo = Params[1];
                res = info.getInfoSuplemento(fideicomiso, codigo);
                break;
            case 45:
                codigo = Params[0];
                sec = Params[1];
                res = info.getListaPersonasRelac(codigo, sec);
                break;
            case 46:
                fideicomiso = Params[0];
                suplemento = Params[1];
                res = info.getInfoSuplementoCred(fideicomiso, suplemento);
                break;
            case 47:
                clave = Params[0];
                alias = Params[1];
                fecIni = Params[2];
                fecFin = Params[3];
                moneda = Params[4];
                asesor = Params[5];
                res = info.getInfoPasivo(clave, alias, fecIni, fecFin, moneda, asesor);
                break;
            case 48:
                clave = Params[0];
                alias = Params[1];
                fecIni = Params[2];
                fecFin = Params[3];
                moneda = Params[4];
                asesor = Params[5];
                res = info.getInfoActivo(clave, alias, fecIni, fecFin, moneda, asesor);
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION DEL CATALOGO SELECCIONADO
    [WebMethod]
    public string getCatalogoGral(int tipo, string[] Params)
    {
        CatalogosGenerales cg = new CatalogosGenerales();
        string res = string.Empty;
        string varAux = string.Empty;
        string entFed = string.Empty;
        string munic = string.Empty;
        string localidad = string.Empty;
        string codPostal = string.Empty;
        string coord = string.Empty;
        string sucursal = string.Empty;
        string sector = string.Empty;
        string giro = string.Empty;
        string actEco = string.Empty;
        string cdgclns = string.Empty;
        string ciclo = string.Empty;
        string clns = string.Empty;
        string usuario = string.Empty;
        string tipoProd = string.Empty;
        string tipoMov = string.Empty;
        string catProd = string.Empty;
        string nomTipoProd = string.Empty;
        switch (tipo)
        {
            case 1:
                res = cg.getPais();
                break;
            case 2:
                res = cg.getEntFed();
                break;
            case 3:
                entFed = Params[0];
                codPostal = Params[1];
                res = cg.getMunicipio(entFed, codPostal);
                break;
            case 4:
                entFed = Params[0];
                munic = Params[1];
                codPostal = Params[2];
                res = cg.getLocalidad(entFed, munic, codPostal);
                break;
            case 5:
                entFed = Params[0];
                munic = Params[1];
                localidad = Params[2];
                codPostal = Params[3];
                res = cg.getColonia(entFed, munic, localidad, codPostal);
                break;
            case 6:
                codPostal = Params[0];
                res = cg.getDirCodPostal(codPostal);
                break;
            case 7:
                sucursal = Params[0];
                res = cg.getDirSucursal(sucursal);
                break;
            case 8:
                sucursal = Params[0];
                res = cg.getAsesorSucursal(sucursal);
                break;
            case 9:
                sector = Params[0];
                giro = Params[1];
                res = cg.getActividadEconomica(sector, giro);
                break;
            case 10:
                sector = Params[0];
                giro = Params[1];
                actEco = Params[2];
                res = cg.getInfoActividadEconomica(sector, giro, actEco);
                break;
            case 11:
                res = cg.getTipoProducto();
                break;
            case 12:
                tipoProd = Params[0];
                sucursal = Params[1];
                res = cg.getProductoCredito(tipoProd, sucursal);
                break;
            case 13:
                res = cg.getDiasEntrega();
                break;
            case 14:
                res = cg.getMoneda();
                break;
            case 15:
                res = cg.getHorarioReunion();
                break;
            case 16:
                res = cg.getTipoCredito();
                break;
            case 17:
                res = cg.getMetodoCobroInteres();
                break;
            case 18:
                res = cg.getDistribucionInteres();
                break;
            case 19:
                res = cg.getInstrumentoCredito();
                break;
            case 20:
                tipoProd = Params[0];
                nomTipoProd = Params[1];
                res = cg.getTipoProducto(tipoProd, nomTipoProd);
                break;
            case 21:
                tipoMov = Params[0];
                res = cg.getJustificaAjuste(tipoMov);
                break;
            case 22:
                res = cg.getCausaRechazo();
                break;
            case 23:
                coord = Params[0];
                res = cg.getAsesor(coord);
                break;
            case 24:
                sucursal = Params[0];
                res = cg.getAsesorSucursal(sucursal);
                break;
            case 25:
                sucursal = Params[0];
                res = cg.getCoordinador(sucursal);
                break;
            case 26:
                res = cg.getExcepcion();
                break;
            case 27:
                res = cg.getGteRegional();
                break;
            case 28:
                res = cg.getActividadOperacion();
                break;
            case 29:
                res = cg.getOrgFond();
                break;
            case 30:
                varAux = Params[0];
                res = cg.getCausaListaNegra(varAux);
                break;
            case 31:
                res = cg.getInstCreditoFondeo();
                break;
            case 32:
                res = cg.getMovsExcedente();
                break;
            case 33:
                res = cg.getBaseCalc();
                break;
            case 34:
                res = cg.getTipoCargo();
                break;
            case 35:
                res = cg.getTipoPersona();
                break;
            case 36:
                res = cg.getOrigenRecursos();
                break;
            case 37:
                res = cg.getDestinoRecursos();
                break;
            case 38:
                res = cg.getBancoDispersion();
                break;
            case 39:
                res = cg.getSector();
                break;
            case 40:
                sector = Params[0];
                res = cg.getGiro(sector);
                break;
            case 41:
                res = cg.getSupervisor();
                break;
            case 42:
                res = cg.getFiguraFideicomiso();
                break;
            case 43:
                res = cg.getRegimenCapital();
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION DEL CATALOGO SELECCIONADO
    [WebMethod]
    public string getCatalogoUsuario(int tipo, string[] Params)
    {
        CatalogosUsuario cu = new CatalogosUsuario();
        string res = string.Empty;
        string usuario = string.Empty;
        switch(tipo){
            case 1:
                usuario = Params[0];
                res = cu.getRegionUsuario(usuario);
                break;
            case 2:
                usuario = Params[0];
                res = cu.getSucursalUsuario(usuario);
                break;
            case 3:
                usuario = Params[0];
                res = cu.getAsesorUsuario(usuario);
                break;
            case 4:
                usuario = Params[0];
                res = cu.getGrupos(usuario);
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION DEL CATALOGO SELECCIONADO
    [WebMethod]
    public string getListado(int tipo, string[] Params)
    {
        InfoListado il = new InfoListado();
        string res = string.Empty;
        string grupo = string.Empty;
        string cdgclns = string.Empty;
        string codigo = string.Empty;
        string nombre = string.Empty;
        string aPaterno = string.Empty;
        string aMaterno = string.Empty;
        string clns = string.Empty;
        string ciclo = string.Empty;
        string cdgclnsRel = string.Empty;
        string cicloRel = string.Empty;
        string clnsRel = string.Empty;
        string fecha = string.Empty;
        string fecFin = string.Empty;
        string fecSolic = string.Empty;
        string tipoProd = string.Empty;
        string prodCred = string.Empty;
        string orgFond = string.Empty;
        string lineaCred = string.Empty;
        string usuario = string.Empty;
        string cdgReg = string.Empty;
        string nomReg = string.Empty;
        string instBanc = string.Empty;
        string sucBanc = string.Empty;
        string cuenta = string.Empty;
        string estatus = string.Empty;
        string sector = string.Empty;
        string giro = string.Empty;
        string fideicomiso = string.Empty;
        string suplemento = string.Empty;
        string clave = string.Empty;
        string alias = string.Empty;
        switch (tipo)
        {
            case 1:
                grupo = Params[0];
                res = il.getListaAcred(grupo);
                break;
            case 2:
                grupo = Params[0];
                res = il.getListaSolic(grupo);
                break;
            case 3:
                grupo = Params[0];
                ciclo = Params[1];
                res = il.getListaAcredSolic(grupo, ciclo);
                break;
            case 4:
                grupo = Params[0];
                fecSolic = Params[1];
                res = il.getListaAcredNvaSolic(grupo, fecSolic);
                break;
            case 5:
                tipoProd = Params[0];
                res = il.getListaProdCred(tipoProd);
                break;
            case 6:
                tipoProd = Params[0];
                prodCred = Params[1];
                res = il.getListaCiclo(tipoProd, prodCred);
                break;
            case 7:
                tipoProd = Params[0];
                clnsRel = Params[1];
                cdgclnsRel = Params[2];
                cicloRel = Params[3];
                cdgclns = Params[4];
                clns = Params[5];
                res = il.getListaAcredPr(tipoProd, clnsRel, cdgclnsRel, cicloRel, cdgclns, clns);
                break;
            case 8:
                res = il.getListaCausaBajaAcred();
                break;
            case 9:
                grupo = Params[0];
                res = il.getListaPrn(grupo);
                break;
            case 10:
                grupo = Params[0];
                ciclo = Params[1];
                res = il.getListaAcredPrn(grupo, ciclo);
                break;
            case 11:
                usuario = Params[0];
                grupo = Params[1];
                nombre = Params[2];
                res = il.getGrupos(usuario, grupo, nombre);
                break;
            case 12:
                usuario = Params[0];
                grupo = Params[1];
                nombre = Params[2];
                tipoProd = Params[3];
                res = il.getGruposTipoProd(usuario, grupo, nombre, tipoProd);
                break;
            case 13:
                usuario = Params[0];
                res = il.getGrupos(usuario);
                break;
            case 14:
                usuario = Params[0];
                res = il.getAcredUsuario(usuario);
                break;
            case 15:
                cdgReg = Params[0];
                nomReg = Params[1];
                res = il.getRegionalESIA(cdgReg, nomReg);
                break;
            case 16:
                cdgReg = Params[0];
                res = il.getListaCoordESIA(cdgReg);
                break;
            case 17:
                usuario = Params[0];
                cdgclns = Params[1];
                nombre = Params[2];
                fecha = Params[3];
                res = il.getGruposDesChq(usuario, cdgclns, nombre, fecha);
                break;
            case 18:
                cdgclns = Params[0];
                ciclo = Params[1];
                res = il.getListaAcredPrcChq(cdgclns, ciclo);
                break;
            case 19:
                usuario = Params[0];
                cdgclns = Params[1];
                aPaterno = Params[2];
                aMaterno = Params[3];
                fecha = Params[4];
                res = il.getAcredDesChq(usuario, cdgclns, aPaterno, aMaterno, fecha);
                break;
            case 20:
                codigo = Params[0];
                nombre = Params[1];
                res = il.getListaOrgFond(codigo, nombre);
                break;
            case 21:
                orgFond = Params[0];
                res = il.getListaLineaCred(orgFond);
                break;
            case 22:
                orgFond = Params[0];
                lineaCred = Params[1];
                res = il.getListaDisposicion(orgFond, lineaCred);
                break;
            case 23:
                cdgclns = Params[0];
                clns = Params[1];
                res = il.getListaMovsGarantia(cdgclns, clns);
                break;
            case 24:
                codigo = Params[0];
                nombre = Params[1];
                res = il.getListaInstBancaria(codigo, nombre);
                break;
            case 25:
                instBanc = Params[0];
                res = il.getListaSucBancaria(instBanc);
                break;
            case 26:
                instBanc = Params[0];
                sucBanc = Params[1];
                res = il.getListaCuentaBancaria(instBanc, sucBanc);
                break;
            case 27:
                cuenta = Params[0];
                usuario = Params[1];
                res = il.getListaChequera(cuenta, usuario);
                break;
            case 28:
                codigo = Params[0];
                nombre = Params[1];
                res = il.getListaInstCred(codigo, nombre);
                break;
            case 29:
                codigo = Params[0];
                res = il.getListaTasaInst(codigo);
                break;
            case 30:
                cdgclns = Params[0];
                res = il.getListaSolicAcredInd(cdgclns);
                break;
            case 31:
                grupo = Params[0];
                ciclo = Params[1];
                res = il.getListaExcepcionGrupo(grupo, ciclo);
                break;
            case 32:
                grupo = Params[0];
                ciclo = Params[1];
                res = il.getListaExcepcionAcred(grupo, ciclo);
                break;
            case 34:
                usuario = Params[0];
                res = il.getListaFondeo(usuario);
                break;
            case 35:
                usuario = Params[0];
                res = il.getListaTasaUsuario(usuario);
                break;
            case 36:
                cdgclns = Params[0];
                res = il.getListaPrnInd(cdgclns);
                break;
            case 37:
                fecha = Params[0];
                res = il.getListaGruposEntPrn(fecha);
                break;
            case 38:
                usuario = Params[0];
                codigo = Params[1];
                nombre = Params[2];
                fecha = Params[3];
                res = il.getGruposDesESIA(usuario, codigo, nombre, fecha); 
                break;
            case 39:
                cuenta = Params[0];
                fecha = Params[1];
                res = il.getAcredOrdenPago(cuenta, fecha);
                break;
            case 40:
                cdgclns = Params[0];
                ciclo = Params[1];
                usuario = Params[2];
                res = il.getListaControlPagos(cdgclns, ciclo, usuario);
                break;
            case 41:
                cdgclns = Params[0];
                clns = Params[1];
                res = il.getListaMovsDevExc(cdgclns, clns);
                break;
            case 42:
                cdgclns = Params[0];
                res = il.getListaPrnDispInd(cdgclns);
                break;
            case 43:
                tipoProd = Params[0];
                prodCred = Params[1];
                res = il.getListaComProd(tipoProd, prodCred);
                break;
            case 44:
                codigo = Params[0];
                nombre = Params[1];
                res = il.getListaTipoMovComision(codigo, nombre);
                break;
            case 45:
                cdgclns = Params[0];
                ciclo = Params[1];
                clns = Params[2];
                res = il.getListaTablaAmort(cdgclns, ciclo, clns);
                break;
            case 46:
                tipoProd = Params[0];
                prodCred = Params[1];
                res = il.getListaPrelacion(tipoProd, prodCred);
                break;
            case 47:
                usuario = Params[0];
                codigo = Params[1];
                aPaterno = Params[2];
                aMaterno = Params[3];
                res = il.getListaPersona(usuario, codigo, aPaterno, aMaterno);
                break;
            case 48:
                codigo = Params[0];
                nombre = Params[1];
                res = il.getPersona(codigo, nombre);
                break;
            case 49:
                codigo = Params[0];
                nombre = Params[1];
                res = il.getListaArtefacto(codigo, nombre);
                break;
            case 50:
                cdgclns = Params[0];
                ciclo = Params[1];
                clns = Params[2];
                res = il.getListaTablaAmortDisp(cdgclns, ciclo, clns);
                break;
            case 51:
                cdgclns = Params[0];
                res = il.getListaNivelRiesgoAcred(cdgclns);
                break;
            case 52:
                codigo = Params[0];
                nombre = Params[1];
                res = il.getListaSector(codigo, nombre);
                break;
            case 53:
                sector = Params[0];
                res = il.getListaGiro(sector);
                break;
            case 54:
                sector = Params[0];
                giro = Params[1];
                res = il.getListaActEco(sector, giro);
                break;
            case 55:
                codigo = Params[0];
                nombre = Params[1];
                res = il.getListaOrgFond(codigo, nombre);
                break;
            case 56:
                codigo = Params[0];
                nombre = Params[1];
                res = il.getListaFideicomiso(codigo, nombre);
                break;
            case 57:
                fideicomiso = Params[0];
                res = il.getListaPartFideicomiso(fideicomiso);
                break;
            case 58:
                fideicomiso = Params[0];
                res = il.getListaMiembroCMFid(fideicomiso);
                break;
            case 59:
                fideicomiso = Params[0];
                res = il.getListaMiembroCTFid(fideicomiso);
                break;
            case 60:
                fideicomiso = Params[0];
                res = il.getListaSuplemento(fideicomiso);
                break;
            case 61:
                fideicomiso = Params[0];
                codigo = Params[1];
                res = il.getListaCuentaSup(fideicomiso, codigo);
                break;
            case 62:
                fideicomiso = Params[0];
                res = il.getListaDelegadoFid(fideicomiso);
                break;
            case 63:
                clave = Params[0];
                alias = Params[1];
                fecha = Params[2];
                fecFin = Params[3];
                res = il.getListaSuplemento(clave, alias, fecha, fecFin);
                break;
            case 64:
                codigo = Params[0];
                res = il.getListaOrgGob(codigo);
                break;
            case 65:
                fideicomiso = Params[0];
                suplemento = Params[1];
                res = il.getListaBusqSup(fideicomiso, suplemento);
                break;
            case 66:
                fideicomiso = Params[0];
                suplemento = Params[1];
                res = il.getListaDocsSup(fideicomiso, suplemento);
                break;
            case 67:
                fideicomiso = Params[0];
                suplemento = Params[1];
                res = il.getListaAcredSup(fideicomiso, suplemento);
                break;
        }
        return res;
    }

    //OBTIENE LA INFORMACION DEL CATALOGO SELECCIONADO
    [WebMethod]
    public string getPrueba()
    {
        InfoRegistro ir = new InfoRegistro();
        InfoListado il = new InfoListado();
        string res = string.Empty;

        //res = ir.getInfoSuplementoCred("0001", "0001");
        //res = ir.getInfoPasivo(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
        res = il.getListaSuplemento(string.Empty, string.Empty, string.Empty, string.Empty);

        return res;
    }
}
