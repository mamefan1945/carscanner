package defpackage;

import android.util.Log;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.GoogleApiManager;
import com.google.android.gms.common.api.internal.zabk;
import com.google.android.gms.common.internal.IAccountAccessor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class oj2 implements Runnable {
    public final /* synthetic */ ConnectionResult a;
    public final /* synthetic */ pj2 b;

    public oj2(pj2 pj2Var, ConnectionResult connectionResult) {
        this.a = connectionResult;
        this.b = pj2Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        IAccountAccessor iAccountAccessor;
        pj2 pj2Var = this.b;
        GoogleApiManager googleApiManager = pj2Var.f;
        Api.Client client = pj2Var.a;
        zabk zabkVar = (zabk) googleApiManager.j.get(pj2Var.b);
        if (zabkVar == null) {
            return;
        }
        ConnectionResult connectionResult = this.a;
        if (!connectionResult.isSuccess()) {
            zabkVar.zac(connectionResult, null);
            return;
        }
        pj2Var.e = true;
        if (client.requiresSignIn()) {
            if (!pj2Var.e || (iAccountAccessor = pj2Var.c) == null) {
                return;
            }
            client.getRemoteService(iAccountAccessor, pj2Var.d);
            return;
        }
        try {
            client.getRemoteService(null, client.getScopesForConnectionlessNonSignIn());
        } catch (SecurityException e) {
            Log.e("GoogleApiManager", "Failed to get service from broker. ", e);
            client.disconnect("Failed to get service from broker.");
            zabkVar.zac(new ConnectionResult(10), null);
        }
    }
}
