package androidx.loader.app;

import android.util.Log;
import androidx.lifecycle.Observer;
import androidx.loader.content.Loader;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements Observer {
    public final Loader a;
    public final LoaderManager.LoaderCallbacks b;
    public boolean c = false;

    public b(Loader loader, LoaderManager.LoaderCallbacks loaderCallbacks) {
        this.a = loader;
        this.b = loaderCallbacks;
    }

    @Override // androidx.lifecycle.Observer
    public final void onChanged(Object obj) {
        boolean z = c.c;
        Loader loader = this.a;
        if (z) {
            Log.v("LoaderManager", "  onLoadFinished in " + loader + ": " + loader.dataToString(obj));
        }
        this.c = true;
        this.b.onLoadFinished(loader, obj);
    }

    public final String toString() {
        return this.b.toString();
    }
}
