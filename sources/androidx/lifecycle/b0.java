package androidx.lifecycle;

import androidx.lifecycle.viewmodel.CreationExtras;
import defpackage.vq0;
import kotlin.jvm.functions.Function0;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b0 implements vq0 {
    public final KClass a;
    public final Function0 b;
    public final Function0 c;
    public final Function0 d;
    public ViewModel e;

    public b0(KClass kClass, Function0 function0, Function0 function1, Function0 function2) {
        kClass.getClass();
        function0.getClass();
        function2.getClass();
        this.a = kClass;
        this.b = function0;
        this.c = function1;
        this.d = function2;
    }

    @Override // defpackage.vq0
    public final Object getValue() {
        ViewModel viewModel = this.e;
        if (viewModel != null) {
            return viewModel;
        }
        ViewModelStore viewModelStore = (ViewModelStore) this.b.invoke();
        ViewModelProvider.Factory factory = (ViewModelProvider.Factory) this.c.invoke();
        CreationExtras creationExtras = (CreationExtras) this.d.invoke();
        ViewModelProvider.Companion.getClass();
        viewModelStore.getClass();
        factory.getClass();
        creationExtras.getClass();
        ViewModel viewModel2 = new ViewModelProvider(viewModelStore, factory, creationExtras).get((KClass<ViewModel>) this.a);
        this.e = viewModel2;
        return viewModel2;
    }
}
