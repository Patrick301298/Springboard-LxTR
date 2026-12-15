import { closestCenter, closestCorners, pointerWithin, type CollisionDetection } from "@dnd-kit/core";

export type DropData = { type: "list" } | { type: "card"; listId: string };

/**
 * Tìm chỗ thả: con trỏ ở trong cột nào trước, rồi tới card gần nhất trong cột đó. So trực tiếp với
 * mọi card thì card ở cột bên cạnh có thể gần hơn, làm chỗ thả nhảy qua lại giữa hai cột.
 */
export const cardCollision: CollisionDetection = (args) => {
  // Kéo bằng bàn phím thì không có con trỏ.
  if (!args.pointerCoordinates) return closestCorners(args);

  const isList = (data?: Partial<DropData>) => data?.type === "list";
  const listHit = pointerWithin({
    ...args,
    droppableContainers: args.droppableContainers.filter((item) => isList(item.data.current)),
  })[0];
  // Ngoài mọi cột: thả ở đây là hủy.
  if (!listHit) return [];

  const cards = args.droppableContainers.filter((item) => {
    const data = item.data.current as DropData | undefined;
    return data?.type === "card" && data.listId === listHit.id;
  });
  return cards.length > 0 ? closestCenter({ ...args, droppableContainers: cards }) : [listHit];
};
