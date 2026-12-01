package defpackage;

import android.content.ComponentCallbacks2;
import android.content.res.Configuration;
import com.bumptech.glide.load.engine.bitmap_recycle.LruBitmapPool;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lt1 extends LruBitmapPool implements ComponentCallbacks2 {
    public static lt1 l;

    @Override // android.content.ComponentCallbacks
    public final void onLowMemory() {
        trimMemory(20);
    }

    @Override // android.content.ComponentCallbacks
    public final void onConfigurationChanged(Configuration configuration) {
    }
}
