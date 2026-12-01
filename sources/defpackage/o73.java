package defpackage;

import android.os.RemoteException;
import com.google.ads.mediation.AbstractAdViewAdapter;
import com.google.android.gms.ads.AdListener;
import com.google.android.gms.ads.LoadAdError;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o73 extends AdListener {
    public final AbstractAdViewAdapter a;
    public final kz0 b;

    public o73(AbstractAdViewAdapter abstractAdViewAdapter, kz0 kz0Var) {
        this.a = abstractAdViewAdapter;
        this.b = kz0Var;
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdClicked() {
        ao aoVar = (ao) this.b;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        sl2 sl2Var = (sl2) aoVar.c;
        if (((k11) aoVar.d) == null) {
            if (sl2Var == null) {
                li3.g("#007 Could not call remote method.", null);
                return;
            } else if (!sl2Var.n) {
                li3.b("Could not call onAdClicked since setOverrideClickHandling is not set to true");
                return;
            }
        }
        li3.b("Adapter called onAdClicked.");
        try {
            ((tv2) aoVar.b).a();
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdClosed() {
        ao aoVar = (ao) this.b;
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
        ((ao) this.b).r(loadAdError);
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdImpression() {
        ao aoVar = (ao) this.b;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        sl2 sl2Var = (sl2) aoVar.c;
        if (((k11) aoVar.d) == null) {
            if (sl2Var == null) {
                li3.g("#007 Could not call remote method.", null);
                return;
            } else if (!sl2Var.m) {
                li3.b("Could not call onAdImpression since setOverrideImpressionRecording is not set to true");
                return;
            }
        }
        li3.b("Adapter called onAdImpression.");
        try {
            ((tv2) aoVar.b).o0();
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdOpened() {
        ao aoVar = (ao) this.b;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdOpened.");
        try {
            ((tv2) aoVar.b).E();
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdLoaded() {
    }
}
