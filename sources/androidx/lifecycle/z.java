package androidx.lifecycle;

import android.app.Application;
import android.os.Bundle;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.savedstate.SavedStateRegistry;
import defpackage.d72;
import defpackage.fc2;
import defpackage.gi0;
import defpackage.gq1;
import defpackage.jj1;
import defpackage.my1;
import defpackage.t6;
import defpackage.tq1;
import defpackage.uq1;
import java.lang.reflect.Constructor;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z extends fc2 implements ViewModelProvider.Factory {
    public final Application a;
    public final c0 b;
    public final Bundle c;
    public final Lifecycle d;
    public final SavedStateRegistry e;

    public z(Application application, tq1 tq1Var, Bundle bundle) {
        c0 c0Var;
        this.e = tq1Var.getSavedStateRegistry();
        this.d = tq1Var.getLifecycle();
        this.c = bundle;
        this.a = application;
        if (application != null) {
            c0.Companion.getClass();
            c0Var = c0.c;
            if (c0Var == null) {
                c0Var = new c0(application);
                c0.c = c0Var;
            }
        } else {
            c0Var = new c0(null);
        }
        this.b = c0Var;
    }

    public final ViewModel a(Class cls, String str) {
        Lifecycle lifecycle = this.d;
        if (lifecycle == null) {
            gi0.i("SavedStateViewModelFactory constructed with empty constructor supports only calls to create(modelClass: Class<T>, extras: CreationExtras).");
            return null;
        }
        boolean zIsAssignableFrom = t6.class.isAssignableFrom(cls);
        Application application = this.a;
        Constructor constructorA = (!zIsAssignableFrom || application == null) ? uq1.a(cls, uq1.b) : uq1.a(cls, uq1.a);
        if (constructorA == null) {
            if (application != null) {
                return this.b.create(cls);
            }
            e0.Companion.getClass();
            e0 e0Var = e0.a;
            if (e0Var == null) {
                e0Var = new e0();
                e0.a = e0Var;
            }
            return e0Var.create(cls);
        }
        SavedStateRegistry savedStateRegistry = this.e;
        savedStateRegistry.getClass();
        Bundle bundleConsumeRestoredStateForKey = savedStateRegistry.consumeRestoredStateForKey(str);
        SavedStateHandle.Companion.getClass();
        SavedStateHandle savedStateHandleA = gq1.a(bundleConsumeRestoredStateForKey, this.c);
        w wVar = new w(str, savedStateHandleA);
        wVar.m(lifecycle, savedStateRegistry);
        j.INSTANCE.getClass();
        j.b(lifecycle, savedStateRegistry);
        ViewModel viewModelB = (!zIsAssignableFrom || application == null) ? uq1.b(cls, constructorA, savedStateHandleA) : uq1.b(cls, constructorA, application, savedStateHandleA);
        viewModelB.addCloseable(j.TAG_SAVED_STATE_HANDLE_CONTROLLER, wVar);
        return viewModelB;
    }

    @Override // androidx.lifecycle.ViewModelProvider.Factory
    public final ViewModel create(Class cls, CreationExtras creationExtras) {
        cls.getClass();
        creationExtras.getClass();
        String str = (String) creationExtras.get(ViewModelProvider.VIEW_MODEL_KEY);
        if (str == null) {
            my1.k("VIEW_MODEL_KEY must always be provided by ViewModelProvider");
            return null;
        }
        if (creationExtras.get(y.SAVED_STATE_REGISTRY_OWNER_KEY) == null || creationExtras.get(y.VIEW_MODEL_STORE_OWNER_KEY) == null) {
            if (this.d != null) {
                return a(cls, str);
            }
            my1.k("SAVED_STATE_REGISTRY_OWNER_KEY andVIEW_MODEL_STORE_OWNER_KEY must be provided in the creation extras tosuccessfully create a ViewModel.");
            return null;
        }
        Application application = (Application) creationExtras.get(c0.APPLICATION_KEY);
        boolean zIsAssignableFrom = t6.class.isAssignableFrom(cls);
        Constructor constructorA = (!zIsAssignableFrom || application == null) ? uq1.a(cls, uq1.b) : uq1.a(cls, uq1.a);
        if (constructorA == null) {
            return this.b.create(cls, creationExtras);
        }
        return (!zIsAssignableFrom || application == null) ? uq1.b(cls, constructorA, y.a(creationExtras)) : uq1.b(cls, constructorA, application, y.a(creationExtras));
    }

    public z() {
        this.b = new c0(null);
    }

    @Override // androidx.lifecycle.ViewModelProvider.Factory
    public final ViewModel create(KClass kClass, CreationExtras creationExtras) {
        kClass.getClass();
        creationExtras.getClass();
        return create(d72.j(kClass), creationExtras);
    }

    @Override // androidx.lifecycle.ViewModelProvider.Factory
    public final ViewModel create(Class cls) {
        cls.getClass();
        String canonicalName = cls.getCanonicalName();
        if (canonicalName != null) {
            return a(cls, canonicalName);
        }
        jj1.h("Local and anonymous classes can not be ViewModels");
        return null;
    }
}
