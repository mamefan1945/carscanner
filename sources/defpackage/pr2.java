package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public enum pr2 {
    RESPONSE_CODE_UNSPECIFIED(-999),
    SERVICE_TIMEOUT(-3),
    FEATURE_NOT_SUPPORTED(-2),
    SERVICE_DISCONNECTED(-1),
    OK(0),
    USER_CANCELED(1),
    SERVICE_UNAVAILABLE(2),
    BILLING_UNAVAILABLE(3),
    ITEM_UNAVAILABLE(4),
    DEVELOPER_ERROR(5),
    ERROR(6),
    ITEM_ALREADY_OWNED(7),
    ITEM_NOT_OWNED(8),
    EXPIRED_OFFER_TOKEN(11),
    NETWORK_ERROR(12);

    public static final n03 b;
    public final int a;

    static {
        yp0 yp0Var = new yp0();
        yp0Var.b = new Object[8];
        yp0Var.a = 0;
        for (pr2 pr2Var : values()) {
            Integer numValueOf = Integer.valueOf(pr2Var.a);
            int i = yp0Var.a + 1;
            Object[] objArrCopyOf = (Object[]) yp0Var.b;
            int length = objArrCopyOf.length;
            int i2 = i + i;
            if (i2 > length) {
                if (i2 > length) {
                    length = length + (length >> 1) + 1;
                    if (length < i2) {
                        int iHighestOneBit = Integer.highestOneBit(i2 - 1);
                        length = iHighestOneBit + iHighestOneBit;
                    }
                    if (length < 0) {
                        length = Integer.MAX_VALUE;
                    }
                }
                objArrCopyOf = Arrays.copyOf(objArrCopyOf, length);
                yp0Var.b = objArrCopyOf;
            }
            int i3 = yp0Var.a;
            int i4 = i3 + i3;
            objArrCopyOf[i4] = numValueOf;
            objArrCopyOf[i4 + 1] = pr2Var;
            yp0Var.a = i3 + 1;
        }
        tx2 tx2Var = (tx2) yp0Var.c;
        if (tx2Var != null) {
            throw tx2Var.a();
        }
        n03 n03VarA = n03.a(yp0Var.a, (Object[]) yp0Var.b, yp0Var);
        tx2 tx2Var2 = (tx2) yp0Var.c;
        if (tx2Var2 != null) {
            throw tx2Var2.a();
        }
        b = n03VarA;
    }

    pr2(int i) {
        this.a = i;
    }
}
