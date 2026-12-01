package defpackage;

import com.bumptech.glide.util.LruCache;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e11 extends LruCache {
    @Override // com.bumptech.glide.util.LruCache
    public final void onItemEvicted(Object obj, Object obj2) {
        f11 f11Var = (f11) obj;
        f11Var.getClass();
        Queue queue = f11.d;
        synchronized (queue) {
            queue.offer(f11Var);
        }
    }
}
