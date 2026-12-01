package defpackage;

import android.util.Log;
import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.Encoder;
import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.data.DataFetcher;
import com.bumptech.glide.load.data.DataRewinder;
import com.bumptech.glide.load.engine.cache.DiskCache;
import com.bumptech.glide.load.model.ModelLoader;
import com.bumptech.glide.util.LogTime;
import java.io.IOException;
import java.util.ArrayList;
import java.util.Collections;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ow1 implements zv, yv {
    public final hw a;
    public final ow b;
    public volatile int c;
    public volatile vv d;
    public volatile Object e;
    public volatile ModelLoader.LoadData f;
    public volatile wv g;

    public ow1(hw hwVar, ow owVar) {
        this.a = hwVar;
        this.b = owVar;
    }

    public final boolean a(Object obj) throws Throwable {
        Throwable th;
        long logTime = LogTime.getLogTime();
        boolean z = false;
        try {
            DataRewinder rewinder = this.a.c.getRegistry().getRewinder(obj);
            Object objRewindAndGet = rewinder.rewindAndGet();
            Encoder sourceEncoder = this.a.c.getRegistry().getSourceEncoder(objRewindAndGet);
            xv xvVar = new xv(sourceEncoder, objRewindAndGet, this.a.i);
            Key key = this.f.sourceKey;
            hw hwVar = this.a;
            wv wvVar = new wv(key, hwVar.n);
            DiskCache diskCacheA = ((t50) hwVar.h).a();
            diskCacheA.put(wvVar, xvVar);
            if (Log.isLoggable("SourceGenerator", 2)) {
                Log.v("SourceGenerator", "Finished encoding source to cache, key: " + wvVar + ", data: " + obj + ", encoder: " + sourceEncoder + ", duration: " + LogTime.getElapsedMillis(logTime));
            }
            if (diskCacheA.get(wvVar) != null) {
                this.g = wvVar;
                this.d = new vv(Collections.singletonList(this.f.sourceKey), this.a, this);
                this.f.fetcher.cleanup();
                return true;
            }
            if (Log.isLoggable("SourceGenerator", 3)) {
                Log.d("SourceGenerator", "Attempt to write: " + this.g + ", data: " + obj + " to the disk cache failed, maybe the disk cache is disabled? Trying to decode the data directly...");
            }
            try {
                this.b.e(this.f.sourceKey, rewinder.rewindAndGet(), this.f.fetcher, this.f.fetcher.getDataSource(), this.f.sourceKey);
                return false;
            } catch (Throwable th2) {
                th = th2;
                z = true;
                if (z) {
                    throw th;
                }
                this.f.fetcher.cleanup();
                throw th;
            }
        } catch (Throwable th3) {
            th = th3;
        }
    }

    @Override // defpackage.yv
    public final void b(Key key, Exception exc, DataFetcher dataFetcher, DataSource dataSource) {
        this.b.b(key, exc, dataFetcher, this.f.fetcher.getDataSource());
    }

    /* JADX WARN: Code duplicated, block: B:12:0x0020  */
    /* JADX WARN: Code duplicated, block: B:25:0x006c  */
    /* JADX WARN: Code duplicated, block: B:33:0x005a A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:34:0x0086 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:35:0x0086 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:37:0x0032 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:38:0x0032 A[SYNTHETIC] */
    @Override // defpackage.zv
    public final boolean c() {
        boolean z;
        hw hwVar;
        if (this.e == null) {
            if (this.d != null) {
            }
            this.d = null;
            this.f = null;
            z = false;
            while (!z) {
                ArrayList arrayListB = this.a.b();
                int i = this.c;
                this.c = i + 1;
                this.f = (ModelLoader.LoadData) arrayListB.get(i);
                if (this.f == null) {
                    if (!this.a.p.isDataCacheable(this.f.fetcher.getDataSource())) {
                        hwVar = this.a;
                        if (hwVar.c.getRegistry().getLoadPath(this.f.fetcher.getDataClass(), hwVar.g, hwVar.k) != null) {
                        }
                    }
                    this.f.fetcher.loadData(this.a.o, new nw1(this, this.f));
                    z = true;
                }
            }
            return z;
        }
        Object obj = this.e;
        this.e = null;
        try {
            if (a(obj)) {
                if (this.d != null || !this.d.c()) {
                    this.d = null;
                    this.f = null;
                    z = false;
                    while (!z && this.c < this.a.b().size()) {
                        ArrayList arrayListB2 = this.a.b();
                        int i2 = this.c;
                        this.c = i2 + 1;
                        this.f = (ModelLoader.LoadData) arrayListB2.get(i2);
                        if (this.f == null) {
                            if (!this.a.p.isDataCacheable(this.f.fetcher.getDataSource())) {
                                hwVar = this.a;
                                if (hwVar.c.getRegistry().getLoadPath(this.f.fetcher.getDataClass(), hwVar.g, hwVar.k) != null) {
                                }
                            }
                            this.f.fetcher.loadData(this.a.o, new nw1(this, this.f));
                            z = true;
                        }
                    }
                    return z;
                }
            }
        } catch (IOException e) {
            if (Log.isLoggable("SourceGenerator", 3)) {
                Log.d("SourceGenerator", "Failed to properly rewind or write data to cache", e);
            }
        }
        return true;
    }

    @Override // defpackage.zv
    public final void cancel() {
        ModelLoader.LoadData loadData = this.f;
        if (loadData != null) {
            loadData.fetcher.cancel();
        }
    }

    @Override // defpackage.yv
    public final void e(Key key, Object obj, DataFetcher dataFetcher, DataSource dataSource, Key key2) {
        this.b.e(key, obj, dataFetcher, this.f.fetcher.getDataSource(), key);
    }
}
