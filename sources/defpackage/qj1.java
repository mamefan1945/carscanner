package defpackage;

import java.lang.reflect.AccessibleObject;
import java.lang.reflect.Method;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class qj1 extends sj1 {
    public final /* synthetic */ Method a;

    public qj1(Method method) {
        this.a = method;
    }

    @Override // defpackage.sj1
    public final boolean a(Object obj, AccessibleObject accessibleObject) {
        try {
            return ((Boolean) this.a.invoke(accessibleObject, obj)).booleanValue();
        } catch (Exception e) {
            oc1.g("Failed invoking canAccess", e);
            return false;
        }
    }
}
