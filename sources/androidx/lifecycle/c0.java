package androidx.lifecycle;

import android.app.Application;
import androidx.lifecycle.viewmodel.CreationExtras;
import defpackage.cc2;
import defpackage.dc2;
import defpackage.gi0;
import defpackage.jj1;
import defpackage.ko0;
import defpackage.t6;
import java.lang.reflect.InvocationTargetException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c0 extends e0 {
    public static c0 c;
    public final Application b;
    public static final cc2 Companion = new cc2();
    public static final CreationExtras.Key<Application> APPLICATION_KEY = new dc2();

    public c0(Application application) {
        this.b = application;
    }

    public final ViewModel a(Class cls, Application application) {
        if (!t6.class.isAssignableFrom(cls)) {
            return super.create(cls);
        }
        try {
            ViewModel viewModel = (ViewModel) cls.getConstructor(Application.class).newInstance(application);
            viewModel.getClass();
            return viewModel;
        } catch (IllegalAccessException e) {
            gi0.k("Cannot create an instance of ", cls, e);
            return null;
        } catch (InstantiationException e2) {
            gi0.k("Cannot create an instance of ", cls, e2);
            return null;
        } catch (NoSuchMethodException e3) {
            gi0.k("Cannot create an instance of ", cls, e3);
            return null;
        } catch (InvocationTargetException e4) {
            gi0.k("Cannot create an instance of ", cls, e4);
            return null;
        }
    }

    @Override // androidx.lifecycle.e0, androidx.lifecycle.ViewModelProvider.Factory
    public final ViewModel create(Class cls, CreationExtras creationExtras) {
        cls.getClass();
        creationExtras.getClass();
        if (this.b != null) {
            return create(cls);
        }
        Application application = (Application) creationExtras.get(APPLICATION_KEY);
        if (application != null) {
            return a(cls, application);
        }
        if (t6.class.isAssignableFrom(cls)) {
            jj1.h("CreationExtras must have an application by `APPLICATION_KEY`");
            return null;
        }
        ko0.INSTANCE.getClass();
        return ko0.a(cls);
    }

    @Override // androidx.lifecycle.e0, androidx.lifecycle.ViewModelProvider.Factory
    public final ViewModel create(Class cls) {
        cls.getClass();
        Application application = this.b;
        if (application != null) {
            return a(cls, application);
        }
        gi0.i("AndroidViewModelFactory constructed with empty constructor works only with create(modelClass: Class<T>, extras: CreationExtras).");
        return null;
    }
}
