package defpackage;

import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.data.DataFetcher;
import com.bumptech.glide.load.engine.DiskCacheStrategy;
import com.bumptech.glide.load.model.ModelLoader;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nw1 implements DataFetcher.DataCallback {
    public final /* synthetic */ ModelLoader.LoadData a;
    public final /* synthetic */ ow1 b;

    public nw1(ow1 ow1Var, ModelLoader.LoadData loadData) {
        this.b = ow1Var;
        this.a = loadData;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher.DataCallback
    public final void a(Exception exc) {
        ow1 ow1Var = this.b;
        ModelLoader.LoadData loadData = this.a;
        ModelLoader.LoadData loadData2 = ow1Var.f;
        if (loadData2 == null || loadData2 != loadData) {
            return;
        }
        ow1 ow1Var2 = this.b;
        ModelLoader.LoadData loadData3 = this.a;
        ow owVar = ow1Var2.b;
        wv wvVar = ow1Var2.g;
        DataFetcher dataFetcher = loadData3.fetcher;
        owVar.b(wvVar, exc, dataFetcher, dataFetcher.getDataSource());
    }

    @Override // com.bumptech.glide.load.data.DataFetcher.DataCallback
    public final void b(Object obj) {
        ow1 ow1Var = this.b;
        ModelLoader.LoadData loadData = this.a;
        ModelLoader.LoadData loadData2 = ow1Var.f;
        if (loadData2 == null || loadData2 != loadData) {
            return;
        }
        ow1 ow1Var2 = this.b;
        ModelLoader.LoadData loadData3 = this.a;
        DiskCacheStrategy diskCacheStrategy = ow1Var2.a.p;
        if (obj != null && diskCacheStrategy.isDataCacheable(loadData3.fetcher.getDataSource())) {
            ow1Var2.e = obj;
            ow1Var2.b.r(mw.SWITCH_TO_SOURCE_SERVICE);
        } else {
            ow owVar = ow1Var2.b;
            Key key = loadData3.sourceKey;
            DataFetcher dataFetcher = loadData3.fetcher;
            owVar.e(key, obj, dataFetcher, dataFetcher.getDataSource(), ow1Var2.g);
        }
    }
}
