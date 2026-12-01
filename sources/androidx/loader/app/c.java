package androidx.loader.app;

import android.os.Bundle;
import android.os.Looper;
import android.util.Log;
import androidx.collection.SparseArrayCompat;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.ViewModelStore;
import androidx.loader.content.Loader;
import defpackage.my1;
import defpackage.ot0;
import java.io.FileDescriptor;
import java.io.PrintWriter;
import java.lang.reflect.Modifier;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends LoaderManager {
    public static boolean c = false;
    public final LifecycleOwner a;
    public final ot0 b;

    public c(LifecycleOwner lifecycleOwner, ViewModelStore viewModelStore) {
        this.a = lifecycleOwner;
        this.b = (ot0) new ViewModelProvider(viewModelStore, ot0.d).get(ot0.class);
    }

    public final Loader a(int i, Bundle bundle, LoaderManager.LoaderCallbacks loaderCallbacks, Loader loader) {
        ot0 ot0Var = this.b;
        try {
            ot0Var.c = true;
            Loader loaderOnCreateLoader = loaderCallbacks.onCreateLoader(i, bundle);
            if (loaderOnCreateLoader == null) {
                throw new IllegalArgumentException("Object returned from onCreateLoader must not be null");
            }
            if (loaderOnCreateLoader.getClass().isMemberClass() && !Modifier.isStatic(loaderOnCreateLoader.getClass().getModifiers())) {
                throw new IllegalArgumentException("Object returned from onCreateLoader must not be a non-static inner member class: " + loaderOnCreateLoader);
            }
            a aVar = new a(i, bundle, loaderOnCreateLoader, loader);
            if (c) {
                Log.v("LoaderManager", "  Created new loader " + aVar);
            }
            ot0Var.b.put(i, aVar);
            ot0Var.c = false;
            Loader loader2 = aVar.n;
            b bVar = new b(loader2, loaderCallbacks);
            LifecycleOwner lifecycleOwner = this.a;
            aVar.observe(lifecycleOwner, bVar);
            b bVar2 = aVar.p;
            if (bVar2 != null) {
                aVar.removeObserver(bVar2);
            }
            aVar.o = lifecycleOwner;
            aVar.p = bVar;
            return loader2;
        } catch (Throwable th) {
            ot0Var.c = false;
            throw th;
        }
    }

    @Override // androidx.loader.app.LoaderManager
    public final void destroyLoader(int i) {
        ot0 ot0Var = this.b;
        boolean z = ot0Var.c;
        SparseArrayCompat sparseArrayCompat = ot0Var.b;
        if (z) {
            my1.k("Called while creating a loader");
            return;
        }
        if (Looper.getMainLooper() != Looper.myLooper()) {
            my1.k("destroyLoader must be called on the main thread");
            return;
        }
        if (c) {
            Log.v("LoaderManager", "destroyLoader in " + this + " of " + i);
        }
        a aVar = (a) sparseArrayCompat.get(i);
        if (aVar != null) {
            aVar.d(true);
            sparseArrayCompat.remove(i);
        }
    }

    @Override // androidx.loader.app.LoaderManager
    public final void dump(String str, FileDescriptor fileDescriptor, PrintWriter printWriter, String[] strArr) {
        SparseArrayCompat sparseArrayCompat = this.b.b;
        if (sparseArrayCompat.size() > 0) {
            printWriter.print(str);
            printWriter.println("Loaders:");
            String str2 = str + "    ";
            for (int i = 0; i < sparseArrayCompat.size(); i++) {
                a aVar = (a) sparseArrayCompat.valueAt(i);
                printWriter.print(str);
                printWriter.print("  #");
                printWriter.print(sparseArrayCompat.keyAt(i));
                printWriter.print(": ");
                printWriter.println(aVar.toString());
                printWriter.print(str2);
                printWriter.print("mId=");
                printWriter.print(aVar.l);
                printWriter.print(" mArgs=");
                printWriter.println(aVar.m);
                printWriter.print(str2);
                printWriter.print("mLoader=");
                Loader loader = aVar.n;
                printWriter.println(loader);
                loader.dump(str2.concat("  "), fileDescriptor, printWriter, strArr);
                if (aVar.p != null) {
                    printWriter.print(str2);
                    printWriter.print("mCallbacks=");
                    printWriter.println(aVar.p);
                    b bVar = aVar.p;
                    String strConcat = str2.concat("  ");
                    bVar.getClass();
                    printWriter.print(strConcat);
                    printWriter.print("mDeliveredData=");
                    printWriter.println(bVar.c);
                }
                printWriter.print(str2);
                printWriter.print("mData=");
                printWriter.println(loader.dataToString(aVar.getValue()));
                printWriter.print(str2);
                printWriter.print("mStarted=");
                printWriter.println(aVar.hasActiveObservers());
            }
        }
    }

    @Override // androidx.loader.app.LoaderManager
    public final Loader getLoader(int i) {
        ot0 ot0Var = this.b;
        if (ot0Var.c) {
            my1.k("Called while creating a loader");
            return null;
        }
        a aVar = (a) ot0Var.b.get(i);
        if (aVar != null) {
            return aVar.n;
        }
        return null;
    }

    @Override // androidx.loader.app.LoaderManager
    public final boolean hasRunningLoaders() {
        b bVar;
        SparseArrayCompat sparseArrayCompat = this.b.b;
        int size = sparseArrayCompat.size();
        for (int i = 0; i < size; i++) {
            a aVar = (a) sparseArrayCompat.valueAt(i);
            if (aVar.hasActiveObservers() && (bVar = aVar.p) != null && !bVar.c) {
                return true;
            }
        }
        return false;
    }

    @Override // androidx.loader.app.LoaderManager
    public final Loader initLoader(int i, Bundle bundle, LoaderManager.LoaderCallbacks loaderCallbacks) {
        ot0 ot0Var = this.b;
        if (ot0Var.c) {
            my1.k("Called while creating a loader");
            return null;
        }
        if (Looper.getMainLooper() != Looper.myLooper()) {
            my1.k("initLoader must be called on the main thread");
            return null;
        }
        a aVar = (a) ot0Var.b.get(i);
        if (c) {
            Log.v("LoaderManager", "initLoader in " + this + ": args=" + bundle);
        }
        if (aVar == null) {
            return a(i, bundle, loaderCallbacks, null);
        }
        if (c) {
            Log.v("LoaderManager", "  Re-using existing loader " + aVar);
        }
        Loader loader = aVar.n;
        b bVar = new b(loader, loaderCallbacks);
        LifecycleOwner lifecycleOwner = this.a;
        aVar.observe(lifecycleOwner, bVar);
        b bVar2 = aVar.p;
        if (bVar2 != null) {
            aVar.removeObserver(bVar2);
        }
        aVar.o = lifecycleOwner;
        aVar.p = bVar;
        return loader;
    }

    @Override // androidx.loader.app.LoaderManager
    public final void markForRedelivery() {
        SparseArrayCompat sparseArrayCompat = this.b.b;
        int size = sparseArrayCompat.size();
        for (int i = 0; i < size; i++) {
            ((a) sparseArrayCompat.valueAt(i)).e();
        }
    }

    @Override // androidx.loader.app.LoaderManager
    public final Loader restartLoader(int i, Bundle bundle, LoaderManager.LoaderCallbacks loaderCallbacks) {
        ot0 ot0Var = this.b;
        if (ot0Var.c) {
            my1.k("Called while creating a loader");
            return null;
        }
        if (Looper.getMainLooper() != Looper.myLooper()) {
            my1.k("restartLoader must be called on the main thread");
            return null;
        }
        if (c) {
            Log.v("LoaderManager", "restartLoader in " + this + ": args=" + bundle);
        }
        a aVar = (a) ot0Var.b.get(i);
        return a(i, bundle, loaderCallbacks, aVar != null ? aVar.d(false) : null);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(128);
        sb.append("LoaderManager{");
        sb.append(Integer.toHexString(System.identityHashCode(this)));
        sb.append(" in ");
        Class<?> cls = this.a.getClass();
        sb.append(cls.getSimpleName());
        sb.append("{");
        sb.append(Integer.toHexString(System.identityHashCode(cls)));
        sb.append("}}");
        return sb.toString();
    }
}
