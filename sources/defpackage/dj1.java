package defpackage;

import android.view.Window;
import androidx.window.area.WindowAreaSessionPresenter;
import androidx.window.extensions.area.ExtensionWindowAreaPresentation;
import androidx.window.extensions.area.WindowAreaComponent;
import java.lang.reflect.Method;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dj1 implements WindowAreaSessionPresenter {
    public dj1(WindowAreaComponent windowAreaComponent, ExtensionWindowAreaPresentation extensionWindowAreaPresentation, int i) {
        Method method;
        windowAreaComponent.getClass();
        extensionWindowAreaPresentation.getPresentationContext().getClass();
        if (i >= 4) {
            extensionWindowAreaPresentation.getWindow();
            return;
        }
        wc1.INSTANCE.getClass();
        Method[] methods = extensionWindowAreaPresentation.getClass().getMethods();
        methods.getClass();
        int length = methods.length;
        int i2 = 0;
        while (true) {
            if (i2 >= length) {
                method = null;
                break;
            }
            method = methods[i2];
            if (im0.c(method != null ? method.getName() : null, "getWindow") && im0.c(method.getReturnType(), Window.class)) {
                break;
            } else {
                i2++;
            }
        }
        if (method == null) {
            return;
        }
    }
}
