package defpackage;

import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.Transformation;
import com.bumptech.glide.load.data.DataFetcher;
import com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool;
import com.bumptech.glide.load.model.ModelLoader;
import com.bumptech.glide.util.pool.GlideTrace;
import java.io.File;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bl1 implements zv, DataFetcher.DataCallback {
    public final ow a;
    public final hw b;
    public int c;
    public int d = -1;
    public Key e;
    public List f;
    public int g;
    public volatile ModelLoader.LoadData h;
    public File i;
    public cl1 j;

    public bl1(hw hwVar, ow owVar) {
        this.b = hwVar;
        this.a = owVar;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher.DataCallback
    public final void a(Exception exc) {
        this.a.b(this.j, exc, this.h.fetcher, DataSource.RESOURCE_DISK_CACHE);
    }

    @Override // com.bumptech.glide.load.data.DataFetcher.DataCallback
    public final void b(Object obj) {
        this.a.e(this.e, obj, this.h.fetcher, DataSource.RESOURCE_DISK_CACHE, this.j);
    }

    @Override // defpackage.zv
    public final boolean c() {
        GlideTrace.beginSection("ResourceCacheGenerator.startNext");
        try {
            ArrayList arrayListA = this.b.a();
            if (arrayListA.isEmpty()) {
                GlideTrace.endSection();
                return false;
            }
            hw hwVar = this.b;
            List<Class<?>> registeredResourceClasses = hwVar.c.getRegistry().getRegisteredResourceClasses(hwVar.d.getClass(), hwVar.g, hwVar.k);
            if (registeredResourceClasses.isEmpty()) {
                if (File.class.equals(this.b.k)) {
                    GlideTrace.endSection();
                    return false;
                }
                throw new IllegalStateException("Failed to find any load path from " + this.b.d.getClass() + " to " + this.b.k);
            }
            while (true) {
                List list = this.f;
                if (list != null) {
                    if (this.g < list.size()) {
                        this.h = null;
                        boolean z = false;
                        while (!z) {
                            if (!(this.g < this.f.size())) {
                                break;
                            }
                            List list2 = this.f;
                            int i = this.g;
                            this.g = i + 1;
                            ModelLoader modelLoader = (ModelLoader) list2.get(i);
                            File file = this.i;
                            hw hwVar2 = this.b;
                            this.h = modelLoader.buildLoadData(file, hwVar2.e, hwVar2.f, hwVar2.i);
                            if (this.h != null) {
                                hw hwVar3 = this.b;
                                if (hwVar3.c.getRegistry().getLoadPath(this.h.fetcher.getDataClass(), hwVar3.g, hwVar3.k) != null) {
                                    this.h.fetcher.loadData(this.b.o, this);
                                    z = true;
                                }
                            }
                        }
                        GlideTrace.endSection();
                        return z;
                    }
                }
                int i2 = this.d + 1;
                this.d = i2;
                if (i2 >= registeredResourceClasses.size()) {
                    int i3 = this.c + 1;
                    this.c = i3;
                    if (i3 >= arrayListA.size()) {
                        GlideTrace.endSection();
                        return false;
                    }
                    this.d = 0;
                }
                Key key = (Key) arrayListA.get(this.c);
                Class<?> cls = registeredResourceClasses.get(this.d);
                Transformation transformationC = this.b.c(cls);
                ArrayPool arrayPool = this.b.c.getArrayPool();
                hw hwVar4 = this.b;
                this.j = new cl1(arrayPool, key, hwVar4.n, hwVar4.e, hwVar4.f, transformationC, cls, hwVar4.i);
                File file2 = ((t50) hwVar4.h).a().get(this.j);
                this.i = file2;
                if (file2 != null) {
                    this.e = key;
                    this.f = this.b.c.getRegistry().getModelLoaders(file2);
                    this.g = 0;
                }
            }
        } catch (Throwable th) {
            GlideTrace.endSection();
            throw th;
        }
    }

    @Override // defpackage.zv
    public final void cancel() {
        ModelLoader.LoadData loadData = this.h;
        if (loadData != null) {
            loadData.fetcher.cancel();
        }
    }
}
