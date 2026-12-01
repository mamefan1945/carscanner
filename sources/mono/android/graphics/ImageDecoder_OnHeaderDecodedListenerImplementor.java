package mono.android.graphics;

import android.graphics.ImageDecoder;
import android.graphics.ImageDecoder$OnHeaderDecodedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ImageDecoder_OnHeaderDecodedListenerImplementor implements IGCUserPeer, ImageDecoder$OnHeaderDecodedListener {
    public static final String __md_methods = "n_onHeaderDecoded:(Landroid/graphics/ImageDecoder;Landroid/graphics/ImageDecoder$ImageInfo;Landroid/graphics/ImageDecoder$Source;)V:GetOnHeaderDecoded_Landroid_graphics_ImageDecoder_Landroid_graphics_ImageDecoder_ImageInfo_Landroid_graphics_ImageDecoder_Source_Handler:Android.Graphics.ImageDecoder+IOnHeaderDecodedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Graphics.ImageDecoder+IOnHeaderDecodedListenerImplementor, Mono.Android", ImageDecoder_OnHeaderDecodedListenerImplementor.class, __md_methods);
    }

    public ImageDecoder_OnHeaderDecodedListenerImplementor() {
        if (getClass() == ImageDecoder_OnHeaderDecodedListenerImplementor.class) {
            TypeManager.Activate("Android.Graphics.ImageDecoder+IOnHeaderDecodedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onHeaderDecoded(ImageDecoder imageDecoder, ImageDecoder.ImageInfo imageInfo, ImageDecoder.Source source);

    @Override // mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    public void onHeaderDecoded(ImageDecoder imageDecoder, ImageDecoder.ImageInfo imageInfo, ImageDecoder.Source source) {
        n_onHeaderDecoded(imageDecoder, imageInfo, source);
    }
}
