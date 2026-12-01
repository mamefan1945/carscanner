package androidx.savedstate;

import android.os.Bundle;
import defpackage.ah2;
import defpackage.e03;
import defpackage.gj1;
import defpackage.uo;
import defpackage.z40;
import defpackage.z91;
import java.util.Arrays;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements SavedStateRegistry.SavedStateProvider {
    public final LinkedHashSet a = new LinkedHashSet();

    public a(SavedStateRegistry savedStateRegistry) {
        savedStateRegistry.registerSavedStateProvider(gj1.COMPONENT_KEY, this);
    }

    @Override // androidx.savedstate.SavedStateRegistry.SavedStateProvider
    public final Bundle saveState() {
        z40.INSTANCE.getClass();
        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        e03.o(gj1.CLASSES_KEY, bundleA, uo.X(this.a));
        return bundleA;
    }
}
