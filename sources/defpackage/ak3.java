package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public enum ak3 {
    VOID(Void.class),
    INT(Integer.class),
    LONG(Long.class),
    FLOAT(Float.class),
    DOUBLE(Double.class),
    BOOLEAN(Boolean.class),
    STRING(String.class),
    BYTE_STRING(hj3.class),
    ENUM(Integer.class),
    MESSAGE(Object.class);

    public final Class a;

    static {
        hj3 hj3Var = hj3.zzb;
    }

    ak3(Class cls) {
        this.a = cls;
    }
}
