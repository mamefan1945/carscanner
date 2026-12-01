package defpackage;

import com.bumptech.glide.Priority;
import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.data.DataFetcher;
import com.bumptech.glide.load.engine.GlideException;
import com.bumptech.glide.util.Preconditions;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c21 implements DataFetcher, DataFetcher.DataCallback {
    public final ArrayList a;
    public final fc1 b;
    public int c;
    public Priority d;
    public DataFetcher.DataCallback e;
    public List f;
    public boolean g;

    public c21(ArrayList arrayList, fc1 fc1Var) {
        this.b = fc1Var;
        Preconditions.checkNotEmpty(arrayList);
        this.a = arrayList;
        this.c = 0;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher.DataCallback
    public final void a(Exception exc) {
        ((List) Preconditions.checkNotNull(this.f)).add(exc);
        c();
    }

    @Override // com.bumptech.glide.load.data.DataFetcher.DataCallback
    public final void b(Object obj) {
        if (obj != null) {
            this.e.b(obj);
        } else {
            c();
        }
    }

    public final void c() {
        if (this.g) {
            return;
        }
        if (this.c < this.a.size() - 1) {
            this.c++;
            loadData(this.d, this.e);
        } else {
            Preconditions.checkNotNull(this.f);
            this.e.a(new GlideException("Fetch failed", new ArrayList(this.f)));
        }
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final void cancel() {
        this.g = true;
        ArrayList arrayList = this.a;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            ((DataFetcher) obj).cancel();
        }
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final void cleanup() {
        List list = this.f;
        if (list != null) {
            this.b.a(list);
        }
        this.f = null;
        ArrayList arrayList = this.a;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            ((DataFetcher) obj).cleanup();
        }
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final Class getDataClass() {
        return ((DataFetcher) this.a.get(0)).getDataClass();
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final DataSource getDataSource() {
        return ((DataFetcher) this.a.get(0)).getDataSource();
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final void loadData(Priority priority, DataFetcher.DataCallback dataCallback) {
        this.d = priority;
        this.e = dataCallback;
        this.f = (List) this.b.b();
        ((DataFetcher) this.a.get(this.c)).loadData(priority, this);
        if (this.g) {
            cancel();
        }
    }
}
