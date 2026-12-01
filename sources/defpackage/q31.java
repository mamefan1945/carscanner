package defpackage;

import androidx.navigation.NavGraphNavigator;
import androidx.navigation.Navigator;
import androidx.navigation.NavigatorProvider;
import androidx.navigation.b;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q31 extends NavigatorProvider {
    public final b c = new b();

    public q31() {
        addNavigator(new NavGraphNavigator(this));
    }

    @Override // androidx.navigation.NavigatorProvider
    public final Navigator getNavigator(String str) {
        str.getClass();
        try {
            return super.getNavigator(str);
        } catch (IllegalStateException unused) {
            b bVar = this.c;
            bVar.getClass();
            return bVar;
        }
    }
}
