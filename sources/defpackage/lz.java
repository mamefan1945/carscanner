package defpackage;

import com.bumptech.glide.disklrucache.DiskLruCache;
import java.util.concurrent.Callable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lz implements Callable {
    public final /* synthetic */ DiskLruCache a;

    public lz(DiskLruCache diskLruCache) {
        this.a = diskLruCache;
    }

    @Override // java.util.concurrent.Callable
    public final Object call() {
        synchronized (this.a) {
            try {
                DiskLruCache diskLruCache = this.a;
                if (diskLruCache.i == null) {
                    return null;
                }
                diskLruCache.K();
                if (this.a.w()) {
                    this.a.I();
                    this.a.k = 0;
                }
                return null;
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
