package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g41 extends k41 {
    public final Class c;

    public g41(Class cls) {
        super(0, cls);
        if (cls.isEnum()) {
            this.c = cls;
        } else {
            kq0.i(cls, " is not an Enum type.");
            throw null;
        }
    }

    @Override // defpackage.k41, androidx.navigation.NavType
    /* JADX INFO: renamed from: c, reason: merged with bridge method [inline-methods] */
    public final Enum parseValue(String str) {
        Object obj;
        str.getClass();
        Class cls = this.c;
        Object[] enumConstants = cls.getEnumConstants();
        enumConstants.getClass();
        int length = enumConstants.length;
        int i = 0;
        while (true) {
            if (i >= length) {
                obj = null;
                break;
            }
            obj = enumConstants[i];
            if (bz1.r(((Enum) obj).name(), str, true)) {
                break;
            }
            i++;
        }
        Enum r3 = (Enum) obj;
        if (r3 != null) {
            return r3;
        }
        StringBuilder sbV = b2.v("Enum value ", str, " not found for type ");
        sbV.append(cls.getName());
        sbV.append('.');
        throw new IllegalArgumentException(sbV.toString());
    }

    @Override // defpackage.k41, androidx.navigation.NavType
    public final String getName() {
        return this.c.getName();
    }
}
