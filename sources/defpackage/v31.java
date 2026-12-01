package defpackage;

import androidx.navigation.NavDeepLink;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class v31 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ NavDeepLink b;

    public /* synthetic */ v31(NavDeepLink navDeepLink, byte b) {
        this.a = b;
        this.b = navDeepLink;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        boolean zContains;
        byte b = this.a;
        NavDeepLink navDeepLink = this.b;
        String str = (String) obj;
        switch (b) {
            case 0:
                str.getClass();
                zContains = navDeepLink.c().contains(str);
                break;
            default:
                str.getClass();
                zContains = navDeepLink.c().contains(str);
                break;
        }
        return Boolean.valueOf(!zContains);
    }
}
