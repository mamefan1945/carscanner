package defpackage;

import androidx.car.app.CarContext;
import com.google.android.datatransport.cct.internal.AndroidClientInfo;
import com.google.firebase.encoders.FieldDescriptor;
import com.google.firebase.encoders.ObjectEncoderContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ub implements j81 {
    public static final ub a = new ub();
    public static final FieldDescriptor b = FieldDescriptor.of("sdkVersion");
    public static final FieldDescriptor c = FieldDescriptor.of("model");
    public static final FieldDescriptor d = FieldDescriptor.of(CarContext.HARDWARE_SERVICE);
    public static final FieldDescriptor e = FieldDescriptor.of("device");
    public static final FieldDescriptor f = FieldDescriptor.of("product");
    public static final FieldDescriptor g = FieldDescriptor.of("osBuild");
    public static final FieldDescriptor h = FieldDescriptor.of("manufacturer");
    public static final FieldDescriptor i = FieldDescriptor.of("fingerprint");
    public static final FieldDescriptor j = FieldDescriptor.of("locale");
    public static final FieldDescriptor k = FieldDescriptor.of("country");
    public static final FieldDescriptor l = FieldDescriptor.of("mccMnc");
    public static final FieldDescriptor m = FieldDescriptor.of("applicationBuild");

    @Override // defpackage.d50
    public final void a(Object obj, Object obj2) {
        AndroidClientInfo androidClientInfo = (AndroidClientInfo) obj;
        ObjectEncoderContext objectEncoderContext = (ObjectEncoderContext) obj2;
        objectEncoderContext.d(b, androidClientInfo.getSdkVersion());
        objectEncoderContext.d(c, androidClientInfo.getModel());
        objectEncoderContext.d(d, androidClientInfo.getHardware());
        objectEncoderContext.d(e, androidClientInfo.getDevice());
        objectEncoderContext.d(f, androidClientInfo.getProduct());
        objectEncoderContext.d(g, androidClientInfo.getOsBuild());
        objectEncoderContext.d(h, androidClientInfo.getManufacturer());
        objectEncoderContext.d(i, androidClientInfo.getFingerprint());
        objectEncoderContext.d(j, androidClientInfo.getLocale());
        objectEncoderContext.d(k, androidClientInfo.getCountry());
        objectEncoderContext.d(l, androidClientInfo.getMccMnc());
        objectEncoderContext.d(m, androidClientInfo.getApplicationBuild());
    }
}
