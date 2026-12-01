package defpackage;

import androidx.lifecycle.viewmodel.ViewModelInitializer;
import java.util.Arrays;
import java.util.Collection;
import java.util.LinkedHashMap;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yk0 {
    public final LinkedHashMap a = new LinkedHashMap();

    public final void a(ln lnVar, Function1 function1) {
        LinkedHashMap linkedHashMap = this.a;
        if (linkedHashMap.containsKey(lnVar)) {
            p5.i(b2.q("A `initializer` with the same `clazz` has already been added: ", lnVar.getQualifiedName(), "."));
        } else {
            linkedHashMap.put(lnVar, new ViewModelInitializer(lnVar, function1));
        }
    }

    public final xk0 b() {
        ic2 ic2Var = ic2.INSTANCE;
        Collection collectionValues = this.a.values();
        ic2Var.getClass();
        collectionValues.getClass();
        ViewModelInitializer[] viewModelInitializerArr = (ViewModelInitializer[]) collectionValues.toArray(new ViewModelInitializer[0]);
        return new xk0((ViewModelInitializer[]) Arrays.copyOf(viewModelInitializerArr, viewModelInitializerArr.length));
    }
}
