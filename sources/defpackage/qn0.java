package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class qn0 {
    public static final i02 a = new i02("COMPLETING_ALREADY");
    public static final i02 COMPLETING_WAITING_CHILDREN = new i02("COMPLETING_WAITING_CHILDREN");
    public static final i02 b = new i02("COMPLETING_RETRY");
    public static final i02 c = new i02("TOO_LATE_TO_CANCEL");
    public static final i02 d = new i02("SEALED");
    public static final s40 e = new s40(false);
    public static final s40 f = new s40(true);

    public static final Object a(Object obj) {
        qk0 qk0Var;
        rk0 rk0Var = obj instanceof rk0 ? (rk0) obj : null;
        return (rk0Var == null || (qk0Var = rk0Var.state) == null) ? obj : qk0Var;
    }
}
