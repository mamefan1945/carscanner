package defpackage;

import android.os.RemoteException;
import com.google.ads.mediation.AbstractAdViewAdapter;
import com.google.android.gms.ads.FullScreenContentCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j43 extends FullScreenContentCallback {
    public final iz0 a;

    public j43(AbstractAdViewAdapter abstractAdViewAdapter, iz0 iz0Var) {
        this.a = iz0Var;
    }

    @Override // com.google.android.gms.ads.FullScreenContentCallback
    public final void onAdDismissedFullScreenContent() {
        ao aoVar = (ao) this.a;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdClosed.");
        try {
            ((tv2) aoVar.b).d();
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.FullScreenContentCallback
    public final void onAdShowedFullScreenContent() {
        ao aoVar = (ao) this.a;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdOpened.");
        try {
            ((tv2) aoVar.b).E();
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }
}
