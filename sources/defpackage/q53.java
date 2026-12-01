package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q53 {
    public static final q53 b = new q53(0);
    public static final q53 c = new q53(1);
    public static final q53 d = new q53(2);
    public static final q53 e = new q53(3);
    public static final q53 f = new q53(4);
    public static final q53 g = new q53(5);
    public static final q53 h = new q53(6);
    public static final q53 i = new q53(7);
    public final /* synthetic */ byte a;

    public /* synthetic */ q53(byte b2) {
        this.a = b2;
    }

    public final boolean a(int i2) {
        oe3 oe3Var;
        switch (this.a) {
            case 0:
                switch (i2) {
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                    case 8:
                        return true;
                    default:
                        return false;
                }
            case 1:
                switch (i2) {
                    default:
                        switch (i2) {
                            case 22:
                            case 23:
                            case 24:
                            case 25:
                            case 26:
                            case 27:
                            case 28:
                            case 29:
                            case 30:
                            case 31:
                            case 32:
                            case 33:
                            case 34:
                            case 35:
                            case 36:
                                break;
                            default:
                                return false;
                        }
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                    case 8:
                    case 9:
                    case 10:
                    case 11:
                    case 12:
                    case 13:
                    case 14:
                    case 15:
                        return true;
                }
                break;
            case 2:
                return he3.b(i2) != null;
            case 3:
                if (i2 == 0) {
                    oe3Var = oe3.BROADCAST_ACTION_UNSPECIFIED;
                } else if (i2 == 1) {
                    oe3Var = oe3.PURCHASES_UPDATED_ACTION;
                } else if (i2 != 2) {
                    oe3Var = i2 != 3 ? null : oe3.ALTERNATIVE_BILLING_ACTION;
                } else {
                    oe3Var = oe3.LOCAL_PURCHASES_UPDATED_ACTION;
                }
                return oe3Var != null;
            case 4:
                return i2 == 0 || i2 == 1 || i2 == 2 || i2 == 3;
            case 5:
                switch (i2) {
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                    case 8:
                    case 9:
                    case 10:
                    case 11:
                    case 12:
                    case 13:
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                        return true;
                    case 14:
                    case 15:
                    case 16:
                    default:
                        return false;
                }
            case 6:
                switch (i2) {
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                        return true;
                    default:
                        return false;
                }
            default:
                return i2 == 0 || i2 == 1;
        }
    }
}
