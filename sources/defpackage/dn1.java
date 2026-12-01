package defpackage;

import androidx.navigation.NavType;
import java.lang.reflect.InvocationTargetException;
import java.util.LinkedHashMap;
import java.util.Map;
import kotlinx.serialization.KSerializer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class dn1 {
    public static final int a(KSerializer kSerializer) {
        int iHashCode = kSerializer.getDescriptor().getSerialName().hashCode();
        int elementsCount = kSerializer.getDescriptor().getElementsCount();
        for (int i = 0; i < elementsCount; i++) {
            iHashCode = (iHashCode * 31) + kSerializer.getDescriptor().getElementName(i).hashCode();
        }
        return iHashCode;
    }

    public static final String b(Object obj, LinkedHashMap linkedHashMap) throws IllegalAccessException, InvocationTargetException {
        KSerializer kSerializerG = ia3.g(pj1.a(obj.getClass()));
        bn1 bn1Var = new bn1(kSerializerG, linkedHashMap);
        kSerializerG.serialize(bn1Var, obj);
        Map mapE = wv0.E(bn1Var.j);
        vn vnVar = new vn(kSerializerG);
        dh dhVar = new dh(mapE, vnVar, (byte) 2);
        int elementsCount = kSerializerG.getDescriptor().getElementsCount();
        for (int i = 0; i < elementsCount; i++) {
            String elementName = kSerializerG.getDescriptor().getElementName(i);
            NavType navType = (NavType) linkedHashMap.get(elementName);
            if (navType == null) {
                throw new IllegalStateException(("Cannot locate NavType for argument [" + elementName + ']').toString());
            }
            dhVar.c(Integer.valueOf(i), elementName, navType);
        }
        return ((String) vnVar.b) + ((String) vnVar.c) + ((String) vnVar.e);
    }
}
