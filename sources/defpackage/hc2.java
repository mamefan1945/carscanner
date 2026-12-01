package defpackage;

import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.ViewModel;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.ViewModelStore;
import androidx.lifecycle.j;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.lifecycle.viewmodel.c;
import androidx.lifecycle.z;
import androidx.savedstate.SavedStateRegistry;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hc2 {
    public final ViewModelStore a;
    public final ViewModelProvider.Factory b;
    public final CreationExtras c;
    public final rc d = new rc(15);

    public hc2(ViewModelStore viewModelStore, ViewModelProvider.Factory factory, CreationExtras creationExtras) {
        this.a = viewModelStore;
        this.b = factory;
        this.c = creationExtras;
    }

    public final ViewModel a(String str, KClass kClass) {
        ViewModel viewModel;
        ViewModel viewModelCreate;
        synchronized (this.d) {
            try {
                viewModel = this.a.get(str);
                if (kClass.isInstance(viewModel)) {
                    Object obj = this.b;
                    if (obj instanceof fc2) {
                        viewModel.getClass();
                        z zVar = (z) ((fc2) obj);
                        Lifecycle lifecycle = zVar.d;
                        if (lifecycle != null) {
                            SavedStateRegistry savedStateRegistry = zVar.e;
                            savedStateRegistry.getClass();
                            j.a(viewModel, savedStateRegistry, lifecycle);
                        }
                    }
                    viewModel.getClass();
                } else {
                    c cVar = new c(this.c);
                    cVar.a(ViewModelProvider.VIEW_MODEL_KEY, str);
                    ViewModelProvider.Factory factory = this.b;
                    try {
                        try {
                            viewModelCreate = factory.create((KClass<ViewModel>) kClass, cVar);
                        } catch (AbstractMethodError unused) {
                            viewModelCreate = factory.create((Class<ViewModel>) d72.j(kClass), cVar);
                        }
                    } catch (AbstractMethodError unused2) {
                        viewModelCreate = factory.create(d72.j(kClass));
                    }
                    viewModel = viewModelCreate;
                    this.a.put(str, viewModel);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return viewModel;
    }
}
