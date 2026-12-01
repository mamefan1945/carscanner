package defpackage;

import android.content.Context;
import android.os.Bundle;
import android.os.Looper;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jv1 extends vg0 implements hk2 {
    public static final /* synthetic */ int zaa = 0;
    public final boolean D;
    public final xq2 E;
    public final Bundle F;
    public final Integer G;

    public jv1(Context context, Looper looper, xq2 xq2Var, Bundle bundle, GoogleApiClient.ConnectionCallbacks connectionCallbacks, GoogleApiClient.OnConnectionFailedListener onConnectionFailedListener) {
        super(context, looper, 44, xq2Var, connectionCallbacks, onConnectionFailedListener);
        this.D = true;
        this.E = xq2Var;
        this.F = bundle;
        this.G = (Integer) xq2Var.f;
    }

    @Override // defpackage.ne
    public final Bundle c() {
        xq2 xq2Var = this.E;
        boolean zEquals = this.h.getPackageName().equals((String) xq2Var.c);
        Bundle bundle = this.F;
        if (!zEquals) {
            bundle.putString("com.google.android.gms.signin.internal.realClientPackageName", (String) xq2Var.c);
        }
        return bundle;
    }

    @Override // defpackage.ne, com.google.android.gms.common.api.Api.Client
    public final boolean requiresSignIn() {
        return this.D;
    }
}
