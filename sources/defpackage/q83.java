package defpackage;

import android.os.RemoteException;
import com.google.android.gms.ads.AdListener;
import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.VideoController;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q83 extends AdListener {
    public final Object a = new Object();
    public AdListener b;
    public final /* synthetic */ u83 c;

    public q83(u83 u83Var) {
        this.c = u83Var;
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdClicked() {
        synchronized (this.a) {
            try {
                AdListener adListener = this.b;
                if (adListener != null) {
                    adListener.onAdClicked();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdClosed() {
        synchronized (this.a) {
            try {
                AdListener adListener = this.b;
                if (adListener != null) {
                    adListener.onAdClosed();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdFailedToLoad(LoadAdError loadAdError) {
        u83 u83Var = this.c;
        VideoController videoController = u83Var.d;
        yy2 yy2Var = u83Var.j;
        r73 r73VarH = null;
        if (yy2Var != null) {
            try {
                r73VarH = yy2Var.h();
            } catch (RemoteException e) {
                li3.g("#007 Could not call remote method.", e);
            }
        }
        videoController.a(r73VarH);
        synchronized (this.a) {
            try {
                AdListener adListener = this.b;
                if (adListener != null) {
                    adListener.onAdFailedToLoad(loadAdError);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdImpression() {
        synchronized (this.a) {
            try {
                AdListener adListener = this.b;
                if (adListener != null) {
                    adListener.onAdImpression();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdLoaded() {
        u83 u83Var = this.c;
        VideoController videoController = u83Var.d;
        yy2 yy2Var = u83Var.j;
        r73 r73VarH = null;
        if (yy2Var != null) {
            try {
                r73VarH = yy2Var.h();
            } catch (RemoteException e) {
                li3.g("#007 Could not call remote method.", e);
            }
        }
        videoController.a(r73VarH);
        synchronized (this.a) {
            try {
                AdListener adListener = this.b;
                if (adListener != null) {
                    adListener.onAdLoaded();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public final void onAdOpened() {
        synchronized (this.a) {
            try {
                AdListener adListener = this.b;
                if (adListener != null) {
                    adListener.onAdOpened();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
