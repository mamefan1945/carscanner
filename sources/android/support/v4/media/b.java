package android.support.v4.media;

import android.media.browse.MediaBrowser;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends MediaBrowser.ItemCallback {
    public final /* synthetic */ MediaBrowserCompat.ItemCallback a;

    public b(MediaBrowserCompat.ItemCallback itemCallback) {
        this.a = itemCallback;
    }

    @Override // android.media.browse.MediaBrowser.ItemCallback
    public final void onError(String str) {
        this.a.onError(str);
    }

    @Override // android.media.browse.MediaBrowser.ItemCallback
    public final void onItemLoaded(MediaBrowser.MediaItem mediaItem) {
        this.a.onItemLoaded(MediaBrowserCompat.MediaItem.fromMediaItem(mediaItem));
    }
}
