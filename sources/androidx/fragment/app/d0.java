package androidx.fragment.app;

import android.app.Application;
import android.content.Context;
import android.content.ContextWrapper;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleRegistry;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.ViewModelStore;
import androidx.lifecycle.ViewModelStoreOwner;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.savedstate.SavedStateRegistry;
import defpackage.qq1;
import defpackage.rq1;
import defpackage.tq1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d0 implements androidx.lifecycle.h, tq1, ViewModelStoreOwner {
    public final Fragment a;
    public final ViewModelStore b;
    public final i c;
    public ViewModelProvider.Factory d;
    public LifecycleRegistry e = null;
    public rq1 f = null;

    public d0(Fragment fragment, ViewModelStore viewModelStore, i iVar) {
        this.a = fragment;
        this.b = viewModelStore;
        this.c = iVar;
    }

    public final void a(Lifecycle.Event event) {
        this.e.handleLifecycleEvent(event);
    }

    public final void b() {
        if (this.e == null) {
            this.e = new LifecycleRegistry(this);
            rq1.Companion.getClass();
            rq1 rq1VarA = qq1.a(this);
            this.f = rq1VarA;
            rq1VarA.a.a();
            this.c.run();
        }
    }

    @Override // androidx.lifecycle.h
    public final CreationExtras getDefaultViewModelCreationExtras() {
        Application application;
        Fragment fragment = this.a;
        Context applicationContext = fragment.requireContext().getApplicationContext();
        while (true) {
            if (!(applicationContext instanceof ContextWrapper)) {
                application = null;
                break;
            }
            if (applicationContext instanceof Application) {
                application = (Application) applicationContext;
                break;
            }
            applicationContext = ((ContextWrapper) applicationContext).getBaseContext();
        }
        androidx.lifecycle.viewmodel.c cVar = new androidx.lifecycle.viewmodel.c(0);
        if (application != null) {
            cVar.a(androidx.lifecycle.c0.APPLICATION_KEY, application);
        }
        cVar.a(androidx.lifecycle.y.SAVED_STATE_REGISTRY_OWNER_KEY, fragment);
        cVar.a(androidx.lifecycle.y.VIEW_MODEL_STORE_OWNER_KEY, this);
        if (fragment.getArguments() != null) {
            cVar.a(androidx.lifecycle.y.DEFAULT_ARGS_KEY, fragment.getArguments());
        }
        return cVar;
    }

    @Override // androidx.lifecycle.h
    public final ViewModelProvider.Factory getDefaultViewModelProviderFactory() {
        Application application;
        Fragment fragment = this.a;
        ViewModelProvider.Factory defaultViewModelProviderFactory = fragment.getDefaultViewModelProviderFactory();
        if (!defaultViewModelProviderFactory.equals(fragment.mDefaultFactory)) {
            this.d = defaultViewModelProviderFactory;
            return defaultViewModelProviderFactory;
        }
        ViewModelProvider.Factory factory = this.d;
        if (factory != null) {
            return factory;
        }
        for (Context applicationContext = fragment.requireContext().getApplicationContext(); applicationContext instanceof ContextWrapper; applicationContext = ((ContextWrapper) applicationContext).getBaseContext()) {
            if (applicationContext instanceof Application) {
                application = (Application) applicationContext;
                androidx.lifecycle.z zVar = new androidx.lifecycle.z(application, fragment, fragment.getArguments());
                this.d = zVar;
                return zVar;
            }
        }
        application = null;
        androidx.lifecycle.z zVar2 = new androidx.lifecycle.z(application, fragment, fragment.getArguments());
        this.d = zVar2;
        return zVar2;
    }

    @Override // androidx.lifecycle.LifecycleOwner
    public final Lifecycle getLifecycle() {
        b();
        return this.e;
    }

    @Override // defpackage.tq1
    public final SavedStateRegistry getSavedStateRegistry() {
        b();
        return this.f.b;
    }

    @Override // androidx.lifecycle.ViewModelStoreOwner
    public final ViewModelStore getViewModelStore() {
        b();
        return this.b;
    }
}
