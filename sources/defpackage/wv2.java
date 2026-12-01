package defpackage;

import android.os.RemoteException;
import com.google.android.gms.ads.AdError;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wv2 implements az0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ tv2 b;
    public final /* synthetic */ bw2 c;

    public /* synthetic */ wv2(bw2 bw2Var, tv2 tv2Var, byte b) {
        this.a = b;
        this.b = tv2Var;
        this.c = bw2Var;
    }

    @Override // defpackage.az0
    public final void f(AdError adError) {
        byte b = this.a;
        bw2 bw2Var = this.c;
        tv2 tv2Var = this.b;
        switch (b) {
            case 0:
                try {
                    li3.b(bw2Var.a.getClass().getCanonicalName() + "failed to loaded mediation ad: ErrorCode = " + adError.getCode() + ". ErrorMessage = " + adError.getMessage() + ". ErrorDomain = " + adError.getDomain());
                    tv2Var.l0(adError.a());
                    tv2Var.u(adError.getCode(), adError.getMessage());
                    tv2Var.R0(adError.getCode());
                } catch (RemoteException e) {
                    li3.d("", e);
                    return;
                }
                break;
            case 1:
                try {
                    li3.b(bw2Var.a.getClass().getCanonicalName() + "failed to loaded mediation ad: ErrorCode = " + adError.getCode() + ". ErrorMessage = " + adError.getMessage() + ". ErrorDomain = " + adError.getDomain());
                    tv2Var.l0(adError.a());
                    tv2Var.u(adError.getCode(), adError.getMessage());
                    tv2Var.R0(adError.getCode());
                } catch (RemoteException e2) {
                    li3.d("", e2);
                    return;
                }
                break;
            case 2:
                try {
                    li3.b(bw2Var.a.getClass().getCanonicalName() + "failed to load mediation ad: ErrorCode = " + adError.getCode() + ". ErrorMessage = " + adError.getMessage() + ". ErrorDomain = " + adError.getDomain());
                    tv2Var.l0(adError.a());
                    tv2Var.u(adError.getCode(), adError.getMessage());
                    tv2Var.R0(adError.getCode());
                } catch (RemoteException e3) {
                    li3.d("", e3);
                    return;
                }
                break;
            case 3:
                try {
                    li3.b(bw2Var.a.getClass().getCanonicalName() + "failed to load mediation ad: ErrorCode = " + adError.getCode() + ". ErrorMessage = " + adError.getMessage() + ". ErrorDomain = " + adError.getDomain());
                    tv2Var.l0(adError.a());
                    tv2Var.u(adError.getCode(), adError.getMessage());
                    tv2Var.R0(adError.getCode());
                } catch (RemoteException e4) {
                    li3.d("", e4);
                }
                break;
            case 4:
                try {
                    li3.b(bw2Var.a.getClass().getCanonicalName() + "failed to load mediation ad: ErrorCode = " + adError.getCode() + ". ErrorMessage = " + adError.getMessage() + ". ErrorDomain = " + adError.getDomain());
                    tv2Var.l0(adError.a());
                    tv2Var.u(adError.getCode(), adError.getMessage());
                    tv2Var.R0(adError.getCode());
                } catch (RemoteException e5) {
                    li3.d("", e5);
                    return;
                }
                break;
            default:
                try {
                    li3.b(bw2Var.a.getClass().getCanonicalName() + "failed to load mediation ad: ErrorCode = " + adError.getCode() + ". ErrorMessage = " + adError.getMessage() + ". ErrorDomain = " + adError.getDomain());
                    tv2Var.l0(adError.a());
                    tv2Var.u(adError.getCode(), adError.getMessage());
                    tv2Var.R0(adError.getCode());
                } catch (RemoteException e6) {
                    li3.d("", e6);
                    return;
                }
                break;
        }
    }
}
