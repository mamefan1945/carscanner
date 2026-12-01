package androidx.loader.app;

import android.os.Bundle;
import android.os.Looper;
import android.util.Log;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.Observer;
import androidx.loader.content.Loader;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends MutableLiveData implements Loader.OnLoadCompleteListener {
    public final int l;
    public final Bundle m;
    public final Loader n;
    public LifecycleOwner o;
    public b p;
    public Loader q;

    public a(int i, Bundle bundle, Loader loader, Loader loader2) {
        this.l = i;
        this.m = bundle;
        this.n = loader;
        this.q = loader2;
        loader.registerListener(i, this);
    }

    public final Loader d(boolean z) {
        if (c.c) {
            Log.v("LoaderManager", "  Destroying: " + this);
        }
        Loader loader = this.n;
        loader.cancelLoad();
        loader.abandon();
        b bVar = this.p;
        if (bVar != null) {
            removeObserver(bVar);
            if (z) {
                Loader loader2 = bVar.a;
                if (bVar.c) {
                    if (c.c) {
                        Log.v("LoaderManager", "  Resetting: " + loader2);
                    }
                    bVar.b.onLoaderReset(loader2);
                }
            }
        }
        loader.unregisterListener(this);
        if ((bVar == null || bVar.c) && !z) {
            return loader;
        }
        loader.reset();
        return this.q;
    }

    public final void e() {
        LifecycleOwner lifecycleOwner = this.o;
        b bVar = this.p;
        if (lifecycleOwner == null || bVar == null) {
            return;
        }
        super.removeObserver(bVar);
        observe(lifecycleOwner, bVar);
    }

    @Override // androidx.lifecycle.LiveData
    public final void onActive() {
        if (c.c) {
            Log.v("LoaderManager", "  Starting: " + this);
        }
        this.n.startLoading();
    }

    @Override // androidx.lifecycle.LiveData
    public final void onInactive() {
        if (c.c) {
            Log.v("LoaderManager", "  Stopping: " + this);
        }
        this.n.stopLoading();
    }

    @Override // androidx.loader.content.Loader.OnLoadCompleteListener
    public final void onLoadComplete(Loader loader, Object obj) {
        if (c.c) {
            Log.v("LoaderManager", "onLoadComplete: " + this);
        }
        if (Looper.myLooper() == Looper.getMainLooper()) {
            setValue(obj);
            return;
        }
        if (c.c) {
            Log.w("LoaderManager", "onLoadComplete was incorrectly called on a background thread");
        }
        postValue(obj);
    }

    @Override // androidx.lifecycle.LiveData
    public final void removeObserver(Observer observer) {
        super.removeObserver(observer);
        this.o = null;
        this.p = null;
    }

    @Override // androidx.lifecycle.MutableLiveData, androidx.lifecycle.LiveData
    public final void setValue(Object obj) {
        super.setValue(obj);
        Loader loader = this.q;
        if (loader != null) {
            loader.reset();
            this.q = null;
        }
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(64);
        sb.append("LoaderInfo{");
        sb.append(Integer.toHexString(System.identityHashCode(this)));
        sb.append(" #");
        sb.append(this.l);
        sb.append(" : ");
        Class<?> cls = this.n.getClass();
        sb.append(cls.getSimpleName());
        sb.append("{");
        sb.append(Integer.toHexString(System.identityHashCode(cls)));
        sb.append("}}");
        return sb.toString();
    }
}
