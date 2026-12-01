package defpackage;

import com.google.android.gms.common.api.Status;
import com.google.android.gms.common.api.internal.StatusExceptionMapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jg0 implements wn, n12, gc3, StatusExceptionMapper {
    public static final jg0 a = new jg0();
    public static final jg0 b = new jg0();
    public static final jg0 c = new jg0();
    public static final jg0 d = new jg0();
    public static final jg0 e = new jg0();
    public static final jg0 f = new jg0();
    public static final jg0 g = new jg0();
    public static final jg0 h = new jg0();
    public static final jg0 i = new jg0();
    public static final jg0 j = new jg0();
    public static final jg0 k = new jg0();
    public static final jg0 l = new jg0();
    public static final jg0 m = new jg0();
    public static final jg0 n = new jg0();
    public static final jg0 o = new jg0();
    public static final jg0 p = new jg0();
    public static final jg0 q = new jg0();
    public static final jg0 r = new jg0();
    public static final jg0 s = new jg0();
    public static final jg0 t = new jg0();
    public static final jg0 u = new jg0();
    public static final jg0 v = new jg0();
    public static final jg0 w = new jg0();
    public static final jg0 x = new jg0();
    public static final jg0 y = new jg0();
    public static final jg0 z = new jg0();
    public static final jg0 A = new jg0();
    public static final jg0 B = new jg0();

    @Override // defpackage.n12
    public int a(CharSequence charSequence, int i2) {
        boolean z2 = false;
        for (int i3 = 0; i3 < i2; i3++) {
            byte directionality = Character.getDirectionality(charSequence.charAt(i3));
            m12 m12Var = q12.LTR;
            if (directionality == 0) {
                z2 = true;
            } else if (directionality == 1 || directionality == 2) {
                return 0;
            }
        }
        return z2 ? 1 : 2;
    }

    @Override // defpackage.gc3
    public qc3 b(Class cls) {
        if (!ra3.class.isAssignableFrom(cls)) {
            jj1.h("Unsupported message type: ".concat(cls.getName()));
            return null;
        }
        try {
            return (qc3) ra3.k(cls.asSubclass(ra3.class)).h(3);
        } catch (Exception e2) {
            oc1.g("Unable to get message info for ".concat(cls.getName()), e2);
            return null;
        }
    }

    @Override // defpackage.gc3
    public boolean c(Class cls) {
        return ra3.class.isAssignableFrom(cls);
    }

    @Override // com.google.android.gms.common.api.internal.StatusExceptionMapper
    public Exception getException(Status status) {
        return status.hasResolution() ? new al1(status) : new r7(status);
    }
}
