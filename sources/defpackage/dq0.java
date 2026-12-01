package defpackage;

import com.google.crypto.tink.proto.KeyStatusType;
import com.google.crypto.tink.tinkkey.KeyHandle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class dq0 {
    public static final /* synthetic */ int[] a;
    public static final /* synthetic */ int[] b;

    static {
        int[] iArr = new int[KeyHandle.KeyStatusType.values().length];
        b = iArr;
        try {
            iArr[KeyHandle.KeyStatusType.ENABLED.ordinal()] = 1;
        } catch (NoSuchFieldError unused) {
        }
        try {
            b[KeyHandle.KeyStatusType.DISABLED.ordinal()] = 2;
        } catch (NoSuchFieldError unused2) {
        }
        try {
            b[KeyHandle.KeyStatusType.DESTROYED.ordinal()] = 3;
        } catch (NoSuchFieldError unused3) {
        }
        int[] iArr2 = new int[KeyStatusType.values().length];
        a = iArr2;
        try {
            iArr2[KeyStatusType.ENABLED.ordinal()] = 1;
        } catch (NoSuchFieldError unused4) {
        }
        try {
            a[KeyStatusType.DISABLED.ordinal()] = 2;
        } catch (NoSuchFieldError unused5) {
        }
        try {
            a[KeyStatusType.DESTROYED.ordinal()] = 3;
        } catch (NoSuchFieldError unused6) {
        }
    }
}
