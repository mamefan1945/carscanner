package androidx.browser.customtabs;

import android.app.PendingIntent;
import android.content.ComponentName;
import android.graphics.Bitmap;
import android.net.Uri;
import android.os.Bundle;
import android.os.RemoteException;
import android.widget.RemoteViews;
import defpackage.lj0;
import defpackage.oj0;
import defpackage.wu;
import defpackage.xu;
import defpackage.yu;
import defpackage.zu;
import java.util.List;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CustomTabsSession {
    public final Object a = new Object();
    public final oj0 b;
    public final lj0 c;
    public final PendingIntent d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PendingSession {
        public final CustomTabsCallback a;
        public final PendingIntent b;

        public PendingSession(CustomTabsCallback customTabsCallback, PendingIntent pendingIntent) {
            this.a = customTabsCallback;
            this.b = pendingIntent;
        }
    }

    public CustomTabsSession(oj0 oj0Var, lj0 lj0Var, PendingIntent pendingIntent) {
        this.b = oj0Var;
        this.c = lj0Var;
        this.d = pendingIntent;
    }

    public static CustomTabsSession createMockSessionForTesting(ComponentName componentName) {
        yu yuVar = new yu();
        yuVar.attachInterface(yuVar, oj0.DESCRIPTOR);
        return new CustomTabsSession(yuVar, new zu(), null);
    }

    public final void a(Bundle bundle) {
        PendingIntent pendingIntent = this.d;
        if (pendingIntent != null) {
            bundle.putParcelable("android.support.customtabs.extra.SESSION_ID", pendingIntent);
        }
    }

    public final Bundle b(Bundle bundle) {
        Bundle bundle2 = new Bundle();
        if (bundle != null) {
            bundle2.putAll(bundle);
        }
        a(bundle2);
        return bundle2;
    }

    public boolean isEngagementSignalsApiAvailable(Bundle bundle) {
        try {
            return this.b.M(this.c, b(bundle));
        } catch (SecurityException e) {
            throw new UnsupportedOperationException("This method isn't supported by the Custom Tabs implementation.", e);
        }
    }

    public boolean mayLaunchUrl(Uri uri, Bundle bundle, List<Bundle> list) {
        try {
            return this.b.o(this.c, uri, b(bundle), list);
        } catch (RemoteException unused) {
            return false;
        }
    }

    public int postMessage(String str, Bundle bundle) {
        int iZ0;
        Bundle bundleB = b(bundle);
        synchronized (this.a) {
            try {
                try {
                    iZ0 = this.b.z0(this.c, str, bundleB);
                } catch (RemoteException unused) {
                    return -2;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return iZ0;
    }

    public void prefetch(Uri uri, PrefetchOptions prefetchOptions) {
        prefetchOptions.getClass();
        Bundle bundle = new Bundle();
        bundle.putBoolean("androidx.browser.customtabs.PrefetchOptions.KEY_REQUIRES_ANONYMOUS_IP_WHEN_CROSS_ORIGIN", prefetchOptions.requiresAnonymousIpWhenCrossOrigin);
        Uri uri2 = prefetchOptions.sourceOrigin;
        if (uri2 != null) {
            bundle.putParcelable("androidx.browser.customtabs.PrefetchOptions.KEY_SOURCE_ORIGIN", uri2);
        }
        try {
            this.b.q(this.c, uri, b(bundle));
        } catch (RemoteException unused) {
        }
    }

    public boolean receiveFile(Uri uri, int i, Bundle bundle) {
        try {
            return this.b.M0(i, this.c, uri, b(bundle));
        } catch (RemoteException unused) {
            return false;
        }
    }

    public boolean requestPostMessageChannel(Uri uri, Uri uri2, Bundle bundle) {
        try {
            Bundle bundle2 = new Bundle();
            if (uri2 != null) {
                bundle2.putParcelable("target_origin", uri2);
            }
            if (this.d != null) {
                a(bundle2);
            }
            if (bundle2.isEmpty()) {
                bundle2 = null;
            }
            lj0 lj0Var = this.c;
            oj0 oj0Var = this.b;
            if (bundle2 == null) {
                return oj0Var.d0(lj0Var, uri);
            }
            bundle.putAll(bundle2);
            return oj0Var.y0(lj0Var, uri, bundle);
        } catch (RemoteException unused) {
            return false;
        }
    }

    public boolean setActionButton(Bitmap bitmap, String str) {
        Bundle bundle = new Bundle();
        bundle.putParcelable("android.support.customtabs.customaction.ICON", bitmap);
        bundle.putString("android.support.customtabs.customaction.DESCRIPTION", str);
        Bundle bundle2 = new Bundle();
        bundle2.putBundle("android.support.customtabs.extra.ACTION_BUTTON_BUNDLE", bundle);
        a(bundle);
        try {
            return this.b.r0(this.c, bundle2);
        } catch (RemoteException unused) {
            return false;
        }
    }

    public boolean setEngagementSignalsCallback(EngagementSignalsCallback engagementSignalsCallback, Bundle bundle) {
        Bundle bundleB = b(bundle);
        try {
            return this.b.Q0(this.c, new wu(engagementSignalsCallback), bundleB);
        } catch (SecurityException e) {
            throw new UnsupportedOperationException("This method isn't supported by the Custom Tabs implementation.", e);
        }
    }

    public boolean setSecondaryToolbarSwipeUpGesture(PendingIntent pendingIntent) {
        Bundle bundle = new Bundle();
        bundle.putParcelable("androidx.browser.customtabs.extra.SECONDARY_TOOLBAR_SWIPE_UP_GESTURE", pendingIntent);
        a(bundle);
        try {
            return this.b.r0(this.c, bundle);
        } catch (RemoteException unused) {
            return false;
        }
    }

    public boolean setSecondaryToolbarViews(RemoteViews remoteViews, int[] iArr, PendingIntent pendingIntent) {
        Bundle bundle = new Bundle();
        bundle.putParcelable("android.support.customtabs.extra.EXTRA_REMOTEVIEWS", remoteViews);
        bundle.putIntArray("android.support.customtabs.extra.EXTRA_REMOTEVIEWS_VIEW_IDS", iArr);
        bundle.putParcelable("android.support.customtabs.extra.EXTRA_REMOTEVIEWS_PENDINGINTENT", pendingIntent);
        a(bundle);
        try {
            return this.b.r0(this.c, bundle);
        } catch (RemoteException unused) {
            return false;
        }
    }

    @Deprecated
    public boolean setToolbarItem(int i, Bitmap bitmap, String str) {
        Bundle bundle = new Bundle();
        bundle.putInt("android.support.customtabs.customaction.ID", i);
        bundle.putParcelable("android.support.customtabs.customaction.ICON", bitmap);
        bundle.putString("android.support.customtabs.customaction.DESCRIPTION", str);
        Bundle bundle2 = new Bundle();
        bundle2.putBundle("android.support.customtabs.extra.ACTION_BUTTON_BUNDLE", bundle);
        a(bundle2);
        try {
            return this.b.r0(this.c, bundle2);
        } catch (RemoteException unused) {
            return false;
        }
    }

    public boolean validateRelationship(int i, Uri uri, Bundle bundle) {
        if (i < 1 || i > 2) {
            return false;
        }
        try {
            return this.b.p(i, this.c, uri, b(bundle));
        } catch (RemoteException unused) {
            return false;
        }
    }

    public boolean setEngagementSignalsCallback(Executor executor, EngagementSignalsCallback engagementSignalsCallback, Bundle bundle) {
        Bundle bundleB = b(bundle);
        try {
            return this.b.Q0(this.c, new xu(executor, engagementSignalsCallback), bundleB);
        } catch (SecurityException e) {
            throw new UnsupportedOperationException("This method isn't supported by the Custom Tabs implementation.", e);
        }
    }

    public void prefetch(List<Uri> list, PrefetchOptions prefetchOptions) {
        prefetchOptions.getClass();
        Bundle bundle = new Bundle();
        bundle.putBoolean("androidx.browser.customtabs.PrefetchOptions.KEY_REQUIRES_ANONYMOUS_IP_WHEN_CROSS_ORIGIN", prefetchOptions.requiresAnonymousIpWhenCrossOrigin);
        Uri uri = prefetchOptions.sourceOrigin;
        if (uri != null) {
            bundle.putParcelable("androidx.browser.customtabs.PrefetchOptions.KEY_SOURCE_ORIGIN", uri);
        }
        try {
            this.b.U(this.c, list, b(bundle));
        } catch (RemoteException unused) {
        }
    }

    public boolean requestPostMessageChannel(Uri uri) {
        return requestPostMessageChannel(uri, null, new Bundle());
    }
}
