package defpackage;

import android.net.Uri;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import androidx.browser.customtabs.CustomTabsCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class su extends lj0 {
    public final Handler a = new Handler(Looper.getMainLooper());
    public final /* synthetic */ CustomTabsCallback b;

    public su(CustomTabsCallback customTabsCallback) {
        this.b = customTabsCallback;
    }

    @Override // defpackage.mj0
    public final Bundle K(String str, Bundle bundle) {
        CustomTabsCallback customTabsCallback = this.b;
        if (customTabsCallback == null) {
            return null;
        }
        return customTabsCallback.extraCallbackWithResult(str, bundle);
    }

    @Override // defpackage.mj0
    public final void S0(String str, Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new ou(this, str, bundle, (byte) 1));
    }

    @Override // defpackage.mj0
    public final void V(Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new nu(this, bundle, (byte) 3));
    }

    @Override // defpackage.mj0
    public final void V0(Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new nu(this, bundle, (byte) 1));
    }

    @Override // defpackage.mj0
    public final void X0(int i, Uri uri, boolean z, Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new pu(this, i, uri, z, bundle));
    }

    @Override // defpackage.mj0
    public final void b0(Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new nu(this, bundle, (byte) 0));
    }

    @Override // defpackage.mj0
    public final void j0(int i, int i2, Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new qu(this, i, i2, bundle));
    }

    @Override // defpackage.mj0
    public final void onNavigationEvent(int i, Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new z9(this, i, bundle, (byte) 2));
    }

    @Override // defpackage.mj0
    public final void onWarmupCompleted(Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new nu(this, bundle, (byte) 2));
    }

    @Override // defpackage.mj0
    public final void t0(String str, Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new ou(this, str, bundle, (byte) 0));
    }

    @Override // defpackage.mj0
    public final void y(int i, int i2, int i3, int i4, int i5, Bundle bundle) {
        if (this.b == null) {
            return;
        }
        this.a.post(new ru(this, i, i2, i3, i4, i5, bundle));
    }
}
