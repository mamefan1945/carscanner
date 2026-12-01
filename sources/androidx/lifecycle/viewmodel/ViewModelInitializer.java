package androidx.lifecycle.viewmodel;

import androidx.lifecycle.ViewModel;
import defpackage.pj1;
import kotlin.jvm.functions.Function1;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ViewModelInitializer<T extends ViewModel> {
    public final KClass a;
    public final Function1 b;

    public ViewModelInitializer(KClass<T> kClass, Function1<? super CreationExtras, ? extends T> function1) {
        kClass.getClass();
        function1.getClass();
        this.a = kClass;
        this.b = function1;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public ViewModelInitializer(Class<T> cls, Function1<? super CreationExtras, ? extends T> function1) {
        this(pj1.a(cls), function1);
        cls.getClass();
        function1.getClass();
    }
}
