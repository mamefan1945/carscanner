package defpackage;

import android.os.RemoteException;
import com.google.ads.mediation.AbstractAdViewAdapter;
import com.google.android.gms.ads.AdListener;
import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.admanager.AppEventListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yr2 extends AdListener implements AppEventListener {
    public final fz0 a;

    public yr2(AbstractAdViewAdapter abstractAdViewAdapter, fz0 fz0Var) {
        this.a = fz0Var;
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdClicked() {
        ao aoVar = (ao) this.a;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdClicked.");
        try {
            ((tv2) aoVar.b).a();
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdClosed() {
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

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdFailedToLoad(LoadAdError loadAdError) {
        ((ao) this.a).p(loadAdError);
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdLoaded() {
        ao aoVar = (ao) this.a;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdLoaded.");
        try {
            ((tv2) aoVar.b).w();
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdOpened() {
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

    @Override // com.google.android.gms.ads.admanager.AppEventListener
    public final void onAppEvent(String str, String str2) {
        ao aoVar = (ao) this.a;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAppEvent.");
        try {
            ((tv2) aoVar.b).E0(str, str2);
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }
}
