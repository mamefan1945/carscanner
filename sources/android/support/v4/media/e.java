package android.support.v4.media;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e implements Runnable {
    public final /* synthetic */ MediaBrowserCompat.ItemCallback a;
    public final /* synthetic */ String b;

    public e(String str, MediaBrowserCompat.ItemCallback itemCallback) {
        this.a = itemCallback;
        this.b = str;
    }

    @Override // java.lang.Runnable
    public final void run() {
        this.a.onError(this.b);
    }
}
