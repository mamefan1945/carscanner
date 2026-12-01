package defpackage;

import com.google.crypto.tink.config.TinkFlag;
import java.util.concurrent.atomic.AtomicBoolean;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ug0 implements TinkFlag {
    public static ug0 b;
    public final AtomicBoolean a;

    public ug0(byte b2) {
        switch (b2) {
            case 1:
                this.a = new AtomicBoolean(false);
                break;
            default:
                this.a = new AtomicBoolean(false);
                break;
        }
    }

    @Override // com.google.crypto.tink.config.TinkFlag
    public boolean getValue() {
        return this.a.get();
    }
}
