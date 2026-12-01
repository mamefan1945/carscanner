package defpackage;

import androidx.lifecycle.ViewModel;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.lifecycle.viewmodel.ViewModelInitializer;
import java.util.Arrays;
import kotlin.jvm.functions.Function1;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xk0 implements ViewModelProvider.Factory {
    public final ViewModelInitializer[] a;

    public xk0(ViewModelInitializer... viewModelInitializerArr) {
        this.a = viewModelInitializerArr;
    }

    @Override // androidx.lifecycle.ViewModelProvider.Factory
    public final ViewModel create(Class cls, CreationExtras creationExtras) {
        ViewModelInitializer viewModelInitializer;
        Function1 function1;
        cls.getClass();
        creationExtras.getClass();
        ic2 ic2Var = ic2.INSTANCE;
        ln lnVarA = pj1.a(cls);
        ViewModelInitializer[] viewModelInitializerArr = this.a;
        ViewModelInitializer[] viewModelInitializerArr2 = (ViewModelInitializer[]) Arrays.copyOf(viewModelInitializerArr, viewModelInitializerArr.length);
        ic2Var.getClass();
        int length = viewModelInitializerArr2.length;
        int i = 0;
        while (true) {
            if (i >= length) {
                viewModelInitializer = null;
                break;
            }
            viewModelInitializer = viewModelInitializerArr2[i];
            if (im0.c(viewModelInitializer.a, lnVarA)) {
                break;
            }
            i++;
        }
        ViewModel viewModel = (viewModelInitializer == null || (function1 = viewModelInitializer.b) == null) ? null : (ViewModel) function1.invoke(creationExtras);
        if (viewModel != null) {
            return viewModel;
        }
        p5.i(b2.p("No initializer set for given class ", lnVarA.getQualifiedName()));
        return null;
    }

    @Override // androidx.lifecycle.ViewModelProvider.Factory
    public final /* synthetic */ ViewModel create(KClass kClass, CreationExtras creationExtras) {
        return b2.a(this, kClass, creationExtras);
    }

    @Override // androidx.lifecycle.ViewModelProvider.Factory
    public final ViewModel create(Class cls) {
        cls.getClass();
        ic2.INSTANCE.getClass();
        throw new UnsupportedOperationException("`Factory.create(String, CreationExtras)` is not implemented. You may need to override the method and provide a custom implementation. Note that using `Factory.create(String)` is not supported and considered an error.");
    }
}
