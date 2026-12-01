package androidx.window;

import defpackage.b2;
import defpackage.dm0;
import defpackage.l80;
import defpackage.w40;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class WindowSdkExtensions {
    public static final Companion Companion = new Companion(0);
    public static WindowSdkExtensionsDecorator b = w40.INSTANCE;
    public final int a;

    public WindowSdkExtensions() {
        l80.INSTANCE.getClass();
        this.a = l80.a();
    }

    public static final WindowSdkExtensions getInstance() {
        return Companion.getInstance();
    }

    public final void a(int i) {
        if (getExtensionVersion() >= i) {
            return;
        }
        StringBuilder sbT = b2.t(i, "This API requires extension version ", ", but the device is on ");
        sbT.append(getExtensionVersion());
        throw new UnsupportedOperationException(sbT.toString());
    }

    public final void b(dm0 dm0Var) {
        int i = dm0Var.a;
        int i2 = dm0Var.b;
        int extensionVersion = getExtensionVersion();
        if (i > extensionVersion || extensionVersion > i2) {
            StringBuilder sb = new StringBuilder("This API requires extension version ");
            sb.append(dm0Var);
            int extensionVersion2 = getExtensionVersion();
            sb.append(", but the device is on ");
            sb.append(extensionVersion2);
            throw new UnsupportedOperationException(sb.toString());
        }
    }

    public int getExtensionVersion() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final WindowSdkExtensions getInstance() {
            return WindowSdkExtensions.b.a(new a());
        }

        public final void overrideDecorator(WindowSdkExtensionsDecorator windowSdkExtensionsDecorator) {
            windowSdkExtensionsDecorator.getClass();
            WindowSdkExtensions.b = windowSdkExtensionsDecorator;
        }

        public final void reset() {
            WindowSdkExtensions.b = w40.INSTANCE;
        }

        private Companion() {
        }
    }
}
