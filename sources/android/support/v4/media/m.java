package android.support.v4.media;

import android.media.browse.MediaBrowser;
import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m extends l {
    @Override // android.support.v4.media.k, android.support.v4.media.c
    public final void a(String str, Bundle bundle, MediaBrowserCompat.SubscriptionCallback subscriptionCallback) {
        if (this.mServiceBinderWrapper != null && this.mServiceVersion >= 2) {
            super.a(str, bundle, subscriptionCallback);
            return;
        }
        MediaBrowser mediaBrowser = this.mBrowserFwk;
        q qVar = subscriptionCallback.a;
        if (bundle == null) {
            mediaBrowser.subscribe(str, qVar);
        } else {
            mediaBrowser.subscribe(str, bundle, qVar);
        }
    }

    @Override // android.support.v4.media.k, android.support.v4.media.c
    public final void b(String str, MediaBrowserCompat.SubscriptionCallback subscriptionCallback) {
        if (this.mServiceBinderWrapper != null && this.mServiceVersion >= 2) {
            super.b(str, subscriptionCallback);
            return;
        }
        MediaBrowser mediaBrowser = this.mBrowserFwk;
        if (subscriptionCallback == null) {
            mediaBrowser.unsubscribe(str);
        } else {
            mediaBrowser.unsubscribe(str, subscriptionCallback.a);
        }
    }
}
