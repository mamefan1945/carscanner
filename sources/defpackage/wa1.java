package defpackage;

import android.app.PictureInPictureParams;
import android.graphics.Rect;
import android.util.Rational;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wa1 {
    public static final wa1 INSTANCE = new wa1();

    public static final PictureInPictureParams a(Rational rational, List list, Rect rect, boolean z, boolean z2) {
        list.getClass();
        PictureInPictureParams pictureInPictureParamsBuild = new PictureInPictureParams.Builder().setAspectRatio(rational).setActions(list).setSourceRectHint(rect).setAutoEnterEnabled(z).setSeamlessResizeEnabled(z2).build();
        pictureInPictureParamsBuild.getClass();
        return pictureInPictureParamsBuild;
    }
}
