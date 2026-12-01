package androidx.lifecycle;

import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.lifecycle.viewmodel.ViewModelInitializer;
import defpackage.gc2;
import defpackage.hc2;
import defpackage.ic2;
import defpackage.jj1;
import defpackage.pj1;
import defpackage.qw;
import defpackage.rx;
import defpackage.xk0;
import java.util.Arrays;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ViewModelProvider {
    public static final d0 Companion = new d0();
    public static final CreationExtras.Key<String> VIEW_MODEL_KEY = new gc2();
    public final hc2 a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Factory {
        public static final Companion Companion = Companion.a;

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public static final /* synthetic */ Companion a = new Companion();

            private Companion() {
            }

            public final Factory from(ViewModelInitializer<?>... viewModelInitializerArr) {
                viewModelInitializerArr.getClass();
                ic2 ic2Var = ic2.INSTANCE;
                ViewModelInitializer[] viewModelInitializerArr2 = (ViewModelInitializer[]) Arrays.copyOf(viewModelInitializerArr, viewModelInitializerArr.length);
                ic2Var.getClass();
                return new xk0((ViewModelInitializer[]) Arrays.copyOf(viewModelInitializerArr2, viewModelInitializerArr2.length));
            }
        }

        <T extends ViewModel> T create(Class<T> cls);

        <T extends ViewModel> T create(Class<T> cls, CreationExtras creationExtras);

        <T extends ViewModel> T create(KClass<T> kClass, CreationExtras creationExtras);
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public ViewModelProvider(ViewModelStoreOwner viewModelStoreOwner) {
        viewModelStoreOwner.getClass();
        boolean z = viewModelStoreOwner instanceof h;
        this(viewModelStoreOwner.getViewModelStore(), z ? ((h) viewModelStoreOwner).getDefaultViewModelProviderFactory() : rx.INSTANCE, z ? ((h) viewModelStoreOwner).getDefaultViewModelCreationExtras() : androidx.lifecycle.viewmodel.b.INSTANCE);
    }

    public static final ViewModelProvider create(ViewModelStoreOwner viewModelStoreOwner, Factory factory, CreationExtras creationExtras) {
        Companion.getClass();
        viewModelStoreOwner.getClass();
        factory.getClass();
        creationExtras.getClass();
        return new ViewModelProvider(viewModelStoreOwner.getViewModelStore(), factory, creationExtras);
    }

    public final <T extends ViewModel> T get(KClass<T> kClass) {
        kClass.getClass();
        ic2.INSTANCE.getClass();
        String qualifiedName = kClass.getQualifiedName();
        if (qualifiedName != null) {
            return (T) this.a.a("androidx.lifecycle.ViewModelProvider.DefaultKey:".concat(qualifiedName), kClass);
        }
        jj1.h("Local and anonymous classes can not be ViewModels");
        return null;
    }

    public static final ViewModelProvider create(ViewModelStore viewModelStore, Factory factory, CreationExtras creationExtras) {
        Companion.getClass();
        viewModelStore.getClass();
        factory.getClass();
        creationExtras.getClass();
        return new ViewModelProvider(viewModelStore, factory, creationExtras);
    }

    public <T extends ViewModel> T get(Class<T> cls) {
        cls.getClass();
        return (T) get(pj1.a(cls));
    }

    private ViewModelProvider(hc2 hc2Var) {
        this.a = hc2Var;
    }

    public final <T extends ViewModel> T get(String str, KClass<T> kClass) {
        str.getClass();
        kClass.getClass();
        return (T) this.a.a(str, kClass);
    }

    public <T extends ViewModel> T get(String str, Class<T> cls) {
        str.getClass();
        cls.getClass();
        return (T) this.a.a(str, pj1.a(cls));
    }

    public /* synthetic */ ViewModelProvider(ViewModelStore viewModelStore, Factory factory, CreationExtras creationExtras, int i, qw qwVar) {
        this(viewModelStore, factory, (i & 4) != 0 ? androidx.lifecycle.viewmodel.b.INSTANCE : creationExtras);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public ViewModelProvider(ViewModelStore viewModelStore, Factory factory, CreationExtras creationExtras) {
        this(new hc2(viewModelStore, factory, creationExtras));
        viewModelStore.getClass();
        factory.getClass();
        creationExtras.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public ViewModelProvider(ViewModelStore viewModelStore, Factory factory) {
        this(viewModelStore, factory, null, 4, null);
        viewModelStore.getClass();
        factory.getClass();
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public ViewModelProvider(ViewModelStoreOwner viewModelStoreOwner, Factory factory) {
        CreationExtras defaultViewModelCreationExtras;
        viewModelStoreOwner.getClass();
        factory.getClass();
        ViewModelStore viewModelStore = viewModelStoreOwner.getViewModelStore();
        if (viewModelStoreOwner instanceof h) {
            defaultViewModelCreationExtras = ((h) viewModelStoreOwner).getDefaultViewModelCreationExtras();
        } else {
            defaultViewModelCreationExtras = androidx.lifecycle.viewmodel.b.INSTANCE;
        }
        this(viewModelStore, factory, defaultViewModelCreationExtras);
    }
}
