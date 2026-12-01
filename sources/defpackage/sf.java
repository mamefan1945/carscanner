package defpackage;

import android.graphics.Bitmap;
import android.os.Handler;
import android.os.Looper;
import android.os.SystemClock;
import android.util.Log;
import com.bumptech.glide.load.engine.bitmap_recycle.BitmapPool;
import com.bumptech.glide.load.engine.cache.MemoryCache;
import com.bumptech.glide.load.engine.prefill.PreFillType;
import com.bumptech.glide.load.resource.bitmap.BitmapResource;
import com.bumptech.glide.util.Util;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sf implements Runnable {
    public final BitmapPool a;
    public final MemoryCache b;
    public final l50 c;
    public final HashSet d;
    public final Handler e;
    public long f;
    public boolean g;

    public sf(BitmapPool bitmapPool, MemoryCache memoryCache, l50 l50Var) {
        Handler handler = new Handler(Looper.getMainLooper());
        this.d = new HashSet();
        this.f = 40L;
        this.a = bitmapPool;
        this.b = memoryCache;
        this.c = l50Var;
        this.e = handler;
    }

    @Override // java.lang.Runnable
    public final void run() {
        l50 l50Var;
        Bitmap bitmapCreateBitmap;
        long jCurrentThreadTimeMillis = SystemClock.currentThreadTimeMillis();
        while (true) {
            l50Var = this.c;
            if (l50Var.a == 0 || SystemClock.currentThreadTimeMillis() - jCurrentThreadTimeMillis >= 32) {
                break;
            }
            ArrayList arrayList = (ArrayList) l50Var.d;
            PreFillType preFillType = (PreFillType) arrayList.get(l50Var.b);
            HashMap map = (HashMap) l50Var.c;
            Integer num = (Integer) map.get(preFillType);
            if (num.intValue() == 1) {
                map.remove(preFillType);
                arrayList.remove(l50Var.b);
            } else {
                map.put(preFillType, Integer.valueOf(num.intValue() - 1));
            }
            l50Var.a--;
            l50Var.b = arrayList.isEmpty() ? 0 : (l50Var.b + 1) % arrayList.size();
            HashSet hashSet = this.d;
            boolean zContains = hashSet.contains(preFillType);
            BitmapPool bitmapPool = this.a;
            if (zContains) {
                bitmapCreateBitmap = Bitmap.createBitmap(preFillType.a, preFillType.b, preFillType.c);
            } else {
                hashSet.add(preFillType);
                bitmapCreateBitmap = bitmapPool.getDirty(preFillType.a, preFillType.b, preFillType.c);
            }
            int bitmapByteSize = Util.getBitmapByteSize(bitmapCreateBitmap);
            MemoryCache memoryCache = this.b;
            if (memoryCache.getMaxSize() - memoryCache.getCurrentSize() >= bitmapByteSize) {
                memoryCache.put(new rf(), BitmapResource.obtain(bitmapCreateBitmap, bitmapPool));
            } else {
                bitmapPool.put(bitmapCreateBitmap);
            }
            if (Log.isLoggable("PreFillRunner", 3)) {
                Log.d("PreFillRunner", "allocated [" + preFillType.a + "x" + preFillType.b + "] " + preFillType.c + " size: " + bitmapByteSize);
            }
        }
        if (this.g || l50Var.a == 0) {
            return;
        }
        long j = this.f;
        this.f = Math.min(4 * j, 1000L);
        this.e.postDelayed(this, j);
    }
}
