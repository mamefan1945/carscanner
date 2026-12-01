package defpackage;

import android.content.Context;
import android.os.RemoteException;
import com.google.android.gms.ads.appopen.AppOpenAd;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jr2 {
    public yy2 a;
    public final Context b;
    public final String c;
    public final j83 d;
    public final AppOpenAd.AppOpenAdLoadCallback e;
    public final nv2 f = new nv2();
    public final pj3 g = pj3.zza;

    public jr2(Context context, String str, j83 j83Var, AppOpenAd.AppOpenAdLoadCallback appOpenAdLoadCallback) {
        this.b = context;
        this.c = str;
        this.d = j83Var;
        this.e = appOpenAdLoadCallback;
    }

    public final void a() {
        j83 j83Var = this.d;
        try {
            long jCurrentTimeMillis = System.currentTimeMillis();
            hk3 hk3Var = new hk3("interstitial_mb", 0, 0, false, 0, 0, null, false, false, false, false, true, false, false, false);
            xq2 xq2Var = is2.e.b;
            Context context = this.b;
            String str = this.c;
            nv2 nv2Var = this.f;
            xq2Var.getClass();
            yy2 yy2Var = (yy2) new no2(xq2Var, context, hk3Var, str, nv2Var).d(context, false);
            this.a = yy2Var;
            if (yy2Var != null) {
                j83Var.m = jCurrentTimeMillis;
                yy2Var.I0(new wq2(this.e, this.c));
                yy2 yy2Var2 = this.a;
                pj3 pj3Var = this.g;
                Context context2 = this.b;
                pj3Var.getClass();
                yy2Var2.k(pj3.a(context2, j83Var));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }
}
