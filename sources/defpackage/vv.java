package defpackage;

import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.data.DataFetcher;
import com.bumptech.glide.load.model.ModelLoader;
import com.bumptech.glide.util.pool.GlideTrace;
import java.io.File;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vv implements zv, DataFetcher.DataCallback {
    public final List a;
    public final hw b;
    public final yv c;
    public int d = -1;
    public Key e;
    public List f;
    public int g;
    public volatile ModelLoader.LoadData h;
    public File i;

    public vv(List list, hw hwVar, yv yvVar) {
        this.a = list;
        this.b = hwVar;
        this.c = yvVar;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher.DataCallback
    public final void a(Exception exc) {
        this.c.b(this.e, exc, this.h.fetcher, DataSource.DATA_DISK_CACHE);
    }

    @Override // com.bumptech.glide.load.data.DataFetcher.DataCallback
    public final void b(Object obj) {
        this.c.e(this.e, obj, this.h.fetcher, DataSource.DATA_DISK_CACHE, this.e);
    }

    @Override // defpackage.zv
    public final boolean c() {
        GlideTrace.beginSection("DataCacheGenerator.startNext");
        while (true) {
            try {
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
                            hw hwVar = this.b;
                            this.h = modelLoader.buildLoadData(file, hwVar.e, hwVar.f, hwVar.i);
                            if (this.h != null) {
                                hw hwVar2 = this.b;
                                if (hwVar2.c.getRegistry().getLoadPath(this.h.fetcher.getDataClass(), hwVar2.g, hwVar2.k) != null) {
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
                if (i2 >= this.a.size()) {
                    GlideTrace.endSection();
                    return false;
                }
                Key key = (Key) this.a.get(this.d);
                hw hwVar3 = this.b;
                File file2 = ((t50) hwVar3.h).a().get(new wv(key, hwVar3.n));
                this.i = file2;
                if (file2 != null) {
                    this.e = key;
                    this.f = this.b.c.getRegistry().getModelLoaders(file2);
                    this.g = 0;
                }
            } catch (Throwable th) {
                GlideTrace.endSection();
                throw th;
            }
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
