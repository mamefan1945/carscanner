package defpackage;

import com.google.firebase.encoders.ValueEncoderContext;
import java.util.Date;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xn0 implements e50 {
    public static final vn0 f;
    public static final vn0 g;
    public final HashMap a;
    public final HashMap b;
    public final un0 c;
    public boolean d;
    public static final un0 e = new un0((byte) 0);
    public static final wn0 h = new wn0();

    /* JADX WARN: Type inference failed for: r0v1, types: [vn0] */
    /* JADX WARN: Type inference failed for: r0v2, types: [vn0] */
    static {
        final byte b = 0;
        f = new ga2() { // from class: vn0
            @Override // defpackage.d50
            public final void a(Object obj, Object obj2) {
                switch (b) {
                    case 0:
                        ((ValueEncoderContext) obj2).b((String) obj);
                        break;
                    default:
                        ((ValueEncoderContext) obj2).c(((Boolean) obj).booleanValue());
                        break;
                }
            }
        };
        final byte b2 = 1;
        g = new ga2() { // from class: vn0
            @Override // defpackage.d50
            public final void a(Object obj, Object obj2) {
                switch (b2) {
                    case 0:
                        ((ValueEncoderContext) obj2).b((String) obj);
                        break;
                    default:
                        ((ValueEncoderContext) obj2).c(((Boolean) obj).booleanValue());
                        break;
                }
            }
        };
    }

    public xn0() {
        HashMap map = new HashMap();
        this.a = map;
        HashMap map2 = new HashMap();
        this.b = map2;
        this.c = e;
        this.d = false;
        map2.put(String.class, f);
        map.remove(String.class);
        map2.put(Boolean.class, g);
        map.remove(Boolean.class);
        map2.put(Date.class, h);
        map.remove(Date.class);
    }

    @Override // defpackage.e50
    public final e50 b(Class cls, j81 j81Var) {
        this.a.put(cls, j81Var);
        this.b.remove(cls);
        return this;
    }
}
