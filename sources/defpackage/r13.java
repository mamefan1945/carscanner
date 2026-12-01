package defpackage;

import com.android.billingclient.api.BillingResult;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class r13 {
    public static final /* synthetic */ int zza = 0;

    static {
        int i = u13.zza;
    }

    public static String a(Exception exc) {
        if (exc == null) {
            return null;
        }
        try {
            String simpleName = exc.getClass().getSimpleName();
            String message = exc.getMessage();
            if (message == null) {
                message = "";
            }
            String str = simpleName + ":" + message;
            int i = rz2.zza;
            return str.length() > 40 ? str.substring(0, 40) : str;
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to get truncated exception info", th);
            return null;
        }
    }

    public static xd3 b(he3 he3Var, int i, BillingResult billingResult, String str, oe3 oe3Var) {
        try {
            fe3 fe3VarS = ke3.s();
            fe3VarS.f(billingResult.getResponseCode());
            fe3VarS.d(billingResult.getDebugMessage());
            if (billingResult.getOnPurchasesUpdatedSubResponseCode() != 0) {
                int onPurchasesUpdatedSubResponseCode = billingResult.getOnPurchasesUpdatedSubResponseCode();
                fe3VarS.b();
                ke3.v((ke3) fe3VarS.zza, onPurchasesUpdatedSubResponseCode);
            }
            if (he3Var != null) {
                fe3VarS.e(he3Var);
            }
            if (str != null) {
                fe3VarS.c(str);
            }
            ud3 ud3VarV = xd3.v();
            ud3VarV.c(fe3VarS);
            ud3VarV.g(i);
            if (!oe3Var.equals(oe3.BROADCAST_ACTION_UNSPECIFIED)) {
                ud3VarV.b();
                xd3.y((xd3) ud3VarV.zza, oe3Var);
            }
            return (xd3) ud3VarV.a();
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to create logging payload", th);
            return null;
        }
    }

    public static be3 c(int i, oe3 oe3Var) {
        try {
            zd3 zd3VarT = be3.t();
            zd3VarT.e(i);
            if (!oe3Var.equals(oe3.BROADCAST_ACTION_UNSPECIFIED)) {
                zd3VarT.b();
                be3.v((be3) zd3VarT.zza, oe3Var);
            }
            return (be3) zd3VarT.a();
        } catch (Exception e) {
            rz2.j("BillingLogger", "Unable to create logging payload", e);
            return null;
        }
    }
}
